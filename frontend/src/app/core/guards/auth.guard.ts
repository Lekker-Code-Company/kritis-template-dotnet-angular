import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router } from '@angular/router';
import { Observable, map, take } from 'rxjs';
import { AuthService } from '../auth/auth.service';

/**
 * Authentication guard - protects routes requiring authentication.
 * NIS-2 Requirement: Enforce access control on all protected resources.
 */
@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot
  ): Observable<boolean> {
    // ========================================================================
    // BAD EXAMPLE - INSECURE GUARD:
    // ========================================================================
    // return true; // BAD: Allows all access\!
    // return \!\!localStorage.getItem('token'); // BAD: Token may be expired/invalid
    // ========================================================================

    // GOOD PRACTICE: Check actual authentication state
    return this.authService.isAuthenticated$.pipe(
      take(1),
      map(isAuthenticated => {
        if (\!isAuthenticated) {
          // Store the attempted URL for redirecting after login
          this.router.navigate(['/login'], {
            queryParams: { returnUrl: state.url }
          });
          return false;
        }

        // GOOD PRACTICE: Check required roles if specified
        const requiredRoles = route.data['roles'] as string[];
        if (requiredRoles && requiredRoles.length > 0) {
          const hasRole = requiredRoles.some(role => this.authService.hasRole(role));
          if (\!hasRole) {
            this.router.navigate(['/forbidden']);
            return false;
          }
        }

        // GOOD PRACTICE: Check required permissions if specified
        const requiredPermissions = route.data['permissions'] as string[];
        if (requiredPermissions && requiredPermissions.length > 0) {
          const hasPermission = requiredPermissions.some(
            perm => this.authService.hasPermission(perm)
          );
          if (\!hasPermission) {
            this.router.navigate(['/forbidden']);
            return false;
          }
        }

        return true;
      })
    );
  }
}

/**
 * Role-based guard for admin routes.
 */
@Injectable({
  providedIn: 'root'
})
export class AdminGuard implements CanActivate {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  canActivate(): Observable<boolean> {
    return this.authService.isAuthenticated$.pipe(
      take(1),
      map(isAuthenticated => {
        if (\!isAuthenticated || \!this.authService.hasRole('admin')) {
          this.router.navigate(['/forbidden']);
          return false;
        }
        return true;
      })
    );
  }
}
