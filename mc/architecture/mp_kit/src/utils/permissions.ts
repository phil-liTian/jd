export function hasPermission(userPermissions: string[], required: string): boolean {
  return userPermissions.includes(required)
}

export function hasRole(userRoles: string[], role: string): boolean {
  return userRoles.includes(role)
}
