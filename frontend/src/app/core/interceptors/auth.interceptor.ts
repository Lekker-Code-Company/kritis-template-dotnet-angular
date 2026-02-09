import { Injectable } from '@angular/core';
import {
  HttpEvent,
  HttpInterceptor,
  HttpHandler,
  HttpRequest,
  HttpErrorResponse,
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthService } from '../auth/auth.service';
import { Router } from '@angular/router';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  intercept(
    request: HttpRequest<any>,
    next: HttpHandler
  ): Observable<HttpEvent<any>> {
    // ========================================================================
    // BAD EXAMPLE - INSECURE REQUEST HANDLING:
    // ========================================================================
    // return next.handle(request); // BAD: Not adding auth token
    // console.log('Request:', request.url, request.body); // BAD: Logging sensitive data
    // ========================================================================

    if (this.isApiRequest(request)) {
      request = this.addAuthHeader(request);
      request = this.addSecurityHeaders(request);
    }

    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse) => this.handleError(error))
    );
  }

  private isApiRequest(request: HttpRequest<any>): boolean {
    const apiUrl = (window as any).__env?.API_URL || '/api';
    return request.url.startsWith(apiUrl) || request.url.startsWith('/api');
  }

  private addAuthHeader(request: HttpRequest<any>): HttpRequest<any> {
    const token = this.authService.getAccessToken();
    if (token) {
      return request.clone({
        setHeaders: { Authorization: 'Bearer ' + token }
      });
    }
    return request;
  }

  private addSecurityHeaders(request: HttpRequest<any>): HttpRequest<any> {
    return request.clone({
      setHeaders: {
        'X-Content-Type-Options': 'nosniff',
        'X-Correlation-ID': this.generateCorrelationId(),
        'Content-Type': 'application/json',
        'Accept': 'application/json',
      },
    });
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    switch (error.status) {
      case 401:
        this.authService.logout();
        this.router.navigate(['/login']);
        break;
      case 403:
        this.router.navigate(['/forbidden']);
        break;
    }
    return throwError(() => ({
      status: error.status,
      message: this.getSafeErrorMessage(error),
    }));
  }

  private getSafeErrorMessage(error: HttpErrorResponse): string {
    switch (error.status) {
      case 400: return 'Invalid request.';
      case 401: return 'Session expired.';
      case 403: return 'Access denied.';
      case 404: return 'Not found.';
      case 500: return 'Server error.';
      default: return 'Unexpected error.';
    }
  }

  private generateCorrelationId(): string {
    return Date.now().toString() + '-' + Math.random().toString(36).substring(2, 11);
  }
}
