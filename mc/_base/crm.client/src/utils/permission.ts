import { useUserStore } from '@/stores/user'

/**
 * 按钮级权限校验。
 * 语义：用户中心未给账号下发任何 CRM 按钮权限点的环境（如共享测试环境老权限体系），
 * 视为「未接入按钮级权限管控」，保持全显；一旦账号被授予任意 CRM 权限点，
 * 未授予的按钮严格隐藏。
 */
const KNOWN_PERMISSION_PATTERNS = [/^API_(customer|value|va|tier)_/, /^Benefit/, /^Tier/, /^Value/, /^CustProgram/, /^LoyaltyProgram/]

export default function checkPermission(value: string): boolean {
  if (!value) return false
  const userStore = useUserStore()
  const hasAnyCrmPoint = userStore.permissions.some((name) => KNOWN_PERMISSION_PATTERNS.some((pattern) => pattern.test(name)))
  if (!hasAnyCrmPoint) return true
  return userStore.hasPermission(value)
}
