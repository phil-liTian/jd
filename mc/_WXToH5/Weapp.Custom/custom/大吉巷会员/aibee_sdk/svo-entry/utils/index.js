export const transToURLParam = function (query) {
  return Object.entries(query).reduce((t, cur) => {
      let total = t;
      let [key, value] = cur;
      if (!total) {
          total += `?${key}=${value}`;
      } else {
          total += `&${key}=${value}`;
      }
      return total;
  }, '');
}

export function resolveURLQuery(url) {
  const params = {};
  if (url.includes('?')) {
      url
          .split('?')
          .pop()
          .split('&')
          .forEach((item) => {
              const [key, value] = item.split('=');
              params[key] = value;
          });
  }
  return params;
}