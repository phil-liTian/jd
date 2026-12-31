import jsCookie from 'js-cookie'
export const getCookie = (name: string) => {
  return jsCookie.get(name)
}
