
import { HttpInterceptorFn } from '@angular/common/http';
import { tap } from 'rxjs';

export const performanceInterceptor: HttpInterceptorFn = (req, next) => {

  const startTime = Date.now();

  return next(req).pipe(

    tap({
      next: () => {

        const endTime = Date.now();

        const executionTime = endTime - startTime;

        console.log(
          `${req.method} ${req.url} completed in ${executionTime} ms`
        );

      }
    })

  );
};
