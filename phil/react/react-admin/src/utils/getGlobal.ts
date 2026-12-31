/*
 * @Author: phil
 * @Date: 2025-06-25 17:48:06
 */
export const getGlobalState = () => {
  const device = /(iPhone|iPad|iPod|iOS|Android)/i.test(navigator.userAgent) ? 'MOBILE' : 'DESKTOP';
  const collapsed = device !== 'DESKTOP';

  return {
    device,
    collapsed,
  } as const;
};
