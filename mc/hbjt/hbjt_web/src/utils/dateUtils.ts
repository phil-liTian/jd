const getTimeYMD = (date: Date) => {
  const Y = date.getFullYear() + '-';
  const M = (date.getMonth() + 1 < 10 ? '0' + (date.getMonth() + 1) : date.getMonth() + 1) + '-';
  const D = (date.getDate() < 10 ? '0' + (date.getDate()) : date.getDate());
  return Y + M + D;
}

const TimeLeaper = (BMW: any) => {
  // 时间处理
  const year = BMW.getFullYear();
  let month = BMW.getMonth() + 1;
  let day = BMW.getDate();
  let hour = BMW.getHours();
  let min = BMW.getMinutes();
  let sec = BMW.getSeconds();
  if (month < 10) {
    month = `0${month}`;
  }
  if (day < 10) {
    day = `0${day}`;
  }
  if (hour < 10) {
    hour = `0${hour}`;
  }
  if (min < 10) {
    min = `0${min}`;
  }
  if (sec < 10) {
    sec = `0${sec}`;
  }
  return `${year}-${month}-${day} ${hour}:${min}:${sec}`;
};

export{ getTimeYMD, TimeLeaper }
