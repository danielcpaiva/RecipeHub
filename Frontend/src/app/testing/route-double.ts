import { convertToParamMap } from '@angular/router';
import { of } from 'rxjs';

export function activatedRouteDouble(
  params: Record<string, string> = {},
  query: Record<string, string> = {},
) {
  const paramMap = convertToParamMap(params);
  const queryParamMap = convertToParamMap(query);
  return {
    snapshot: { paramMap, queryParamMap },
    paramMap: of(paramMap),
    queryParamMap: of(queryParamMap),
  };
}
