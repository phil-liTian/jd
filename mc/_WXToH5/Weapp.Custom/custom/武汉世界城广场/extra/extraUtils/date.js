export function dateDiffInDays (date1, date2) {
  const milisecondsPerDay = 1000 * 60 * 60 * 24
  const date1Ms = date1.getTime()
  const date2Ms = date2.getTime()
  const differenceInMs = Math.abs(date2Ms - date1Ms)
  return Math.ceil(differenceInMs / milisecondsPerDay)
}

export function dateDiffInYears (date1, date2) {
  const date1Year = date1.getFullYear()
  const date2Year = date2.getFullYear()
  return date2Year - date1Year + 1
}

