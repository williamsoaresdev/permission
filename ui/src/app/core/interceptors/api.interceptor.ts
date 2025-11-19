import { HttpInterceptorFn } from '@angular/common/http';

export const apiInterceptor: HttpInterceptorFn = (req, next) => {
  const apiReq = req.clone({
    url: `http://localhost:5174${req.url}`,
    setHeaders: {
      'Content-Type': 'application/json'
    }
  });
  return next(apiReq);
};
