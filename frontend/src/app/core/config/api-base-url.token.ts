import { InjectionToken } from '@angular/core';

export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => {
    // Local dev default. Override by providing this token in `app.config.ts`
    // or via build-time replacement if your delivery pipeline supports it.
    return 'http://localhost:8080';
  }
});

