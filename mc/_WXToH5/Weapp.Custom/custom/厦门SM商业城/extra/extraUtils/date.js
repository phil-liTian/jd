export function dateDiffInDays (date1, date2) {
  const milisecondsPerDay = 1000 * 60 * 60 * 24
  const date1Ms = date1.getTime()
  const date2Ms = date2.getTime()

  const differenceInMs = Math.abs(date2Ms - date1Ms)

  return Math.round(differenceInMs / milisecondsPerDay)
}

