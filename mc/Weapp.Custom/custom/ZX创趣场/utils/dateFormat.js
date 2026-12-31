/**
 * 对日期进行加减运算
 * @param {Date} date - 原始日期
 * @param {Object} options - 加减选项
 * @param {number} [options.days=0] - 要加减的天数
 * @param {number} [options.months=0] - 要加减的月数
 * @returns {Date} 计算后的新日期
 */
export function calcDate(date, { days = 0, months = 0 } = {}) {
  const newDate = date instanceof Date ? date : new Date(date);
  if (months) {
    newDate.setMonth(newDate.getMonth() + months);
  }
  if (days) {
    newDate.setDate(newDate.getDate() + days);
  }
  return newDate;
}

const REGEX_FORMAT =
	/* #__PURE__ */ /[YMDHhms]o|\[([^\]]+)\]|Y{1,4}|M{1,4}|D{1,2}|d{1,4}|H{1,2}|h{1,2}|a{1,2}|A{1,2}|m{1,2}|s{1,2}|Z{1,2}|SSS/g;
export function formatDate(
	date,
	formatStr,
	options = {}
) {
	const year = date.getFullYear();
	const month = date.getMonth();
	const days = date.getDate();
	const hours = date.getHours();
	const minutes = date.getMinutes();
	const seconds = date.getSeconds();
	const milliseconds = date.getMilliseconds();
	const day = date.getDay();

	const matched = {
		Yo: () => formatOrdinal(year), // 序数格式化年份
		Y: () => year,
		YY: () => String(year).slice(2),
		YYYY: () => year,
		Mo: () => formatOrdinal(month + 1),
		M: () => month + 1,
		MM: () => `${month + 1}`.padStart(2, '0'),
		MMM: () =>
			date.toLocaleDateString(toValue(options.locales), {
				month: 'short'
			}),
		MMMM: () =>
			date.toLocaleDateString(toValue(options.locales), {
				month: 'long'
			}),
		Do: () => formatOrdinal(days),
		D: () => days,
		DD: () => `${days}`.padStart(2, '0'),
		H: () => hours,
		HH: () => `${hours}`.padStart(2, '0'), // 24小时制
		h: () => hours % 12 || 12, // 12小时制
		hh: () => `${hours % 12 || 12}`.padStart(2, '0'),
		m: () => minutes,
		mm: () => `${minutes}`.padStart(2, '0'),
		s: () => seconds,
		ss: () => `${seconds}`.padStart(2, '0'),
		SSS: () => `${milliseconds}`.padStart(3, '0'),
		d: () => day,
		dd: () =>
			date.toLocaleDateString(options.locales, {
				weekday: 'narrow'
			}),
		ddd: () => {
			const day = date.getDay();
			return ['周日', '周一', '周二', '周三', '周四', '周五', '周六'][day]

			// try {
			// 	return date.toLocaleDateString(options.locales || 'zh-CN', {
			// 		weekday: 'short'
			// 	});
			// } catch (e) {
			// 	console.log('e', e);
				
			// }
		},
		dddd: () =>
			date.toLocaleDateString(options.locales, {
				weekday: 'long'
			}),
		A: () => defaultMeridiem(hours, minutes, false, false),
		AA: () => defaultMeridiem(hours, minutes, false, true),
		a: () => defaultMeridiem(hours, minutes, true, false),
		aa: () => defaultMeridiem(hours, minutes, true, true)
	};

	return formatStr.replace(REGEX_FORMAT, (match, $1) => {
		return $1 ?? matched[match]?.() ?? match;
	});
}
