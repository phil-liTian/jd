export function projectHandle(arr, length) {
  arr = arr || [];
  const newarr = [...arr];
  if (length) {
    newarr.splice(length);
  }

  const result = newarr.map(item => {
    return item.name;
  });
  return result.join("、");
}

export function resultHandle(arr, localarr) {
  arr = arr || [];
  const newarr = [...arr],
    result = [];

  newarr.forEach(item => {
    result.push(localarr[item]);
  });

  return result.join("、");
}