export function resolveURLQuery (url) {
  const params = {};
  if (url.includes("?")) {
    url
      .split("?")
      .pop()
      .split("&")
      .forEach(item => {
        const [key, value] = item.split("=");
        params[key] = value;
      });
  }
  return params;
};

export function transToURLSearch (query) {
  return Object.entries(query).reduce((total, cur) => {
    const [key, value] = cur;
    if (!total) {
      total += `?${key}=${value}`;
    } else {
      total += `&${key}=${value}`;
    }
    return total;
  }, '')
};