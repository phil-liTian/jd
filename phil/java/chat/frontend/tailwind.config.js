/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{ts,tsx}'],
  theme: {
    extend: {
      colors: {
        // 桌面深色（Slack/Discord 风）
        app: '#1e1f22', side: '#2b2d31', main: '#313338',
        hover: '#35373c', active: '#404249', input: '#383a40',
        brand: '#5865f2', online: '#23a55a', danger: '#f23f43',
        // H5 浅色（微信风）
        wxbg: '#f5f5f7', wxgreen: '#07c160', wxbubble: '#95ec69',
      },
      screens: {
        // < md 视为 H5，>= md 视为桌面
        h5: { max: '767px' },
      },
    },
  },
  plugins: [],
}
