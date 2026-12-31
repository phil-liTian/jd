import instance from './instance'

export const getUserExpiredBonus = data => instance('api/user/Bonus/GetUserExpiredBonus', data)
