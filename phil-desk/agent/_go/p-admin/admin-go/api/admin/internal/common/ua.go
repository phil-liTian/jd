package common

import (
	"regexp"
	"strings"
)

// UserAgentInfo 存储解析后的 User-Agent 信息
type UserAgentInfo struct {
	OS      string // 操作系统
	Browser string // 浏览器
}

// ParseUserAgent 解析 User-Agent 字符串，返回操作系统和浏览器信息
func ParseUserAgent(ua string) UserAgentInfo {
	if ua == "" {
		return UserAgentInfo{OS: "-", Browser: "-"}
	}

	return UserAgentInfo{
		OS:      parseOS(ua),
		Browser: parseBrowser(ua),
	}
}

// parseOS 解析操作系统
func parseOS(ua string) string {
	ua = strings.ToLower(ua)

	// Windows
	if strings.Contains(ua, "windows nt 10") {
		return "Windows 10/11"
	}
	if strings.Contains(ua, "windows nt 6.3") {
		return "Windows 8.1"
	}
	if strings.Contains(ua, "windows nt 6.2") {
		return "Windows 8"
	}
	if strings.Contains(ua, "windows nt 6.1") {
		return "Windows 7"
	}
	if strings.Contains(ua, "windows nt 6.0") {
		return "Windows Vista"
	}
	if strings.Contains(ua, "windows nt 5.1") {
		return "Windows XP"
	}
	if strings.Contains(ua, "windows") {
		return "Windows"
	}

	// macOS
	if strings.Contains(ua, "mac os x") || strings.Contains(ua, "macos") {
		// 提取版本号
		re := regexp.MustCompile(`mac os x (\d+[._]\d+)`)
		if match := re.FindStringSubmatch(ua); len(match) > 1 {
			version := strings.ReplaceAll(match[1], "_", ".")
			return "macOS " + version
		}
		return "macOS"
	}

	// Linux
	if strings.Contains(ua, "linux") {
		if strings.Contains(ua, "ubuntu") {
			return "Ubuntu Linux"
		}
		if strings.Contains(ua, "debian") {
			return "Debian Linux"
		}
		if strings.Contains(ua, "centos") {
			return "CentOS Linux"
		}
		return "Linux"
	}

	// Android
	if strings.Contains(ua, "android") {
		re := regexp.MustCompile(`android (\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(ua); len(match) > 1 {
			return "Android " + match[1]
		}
		return "Android"
	}

	// iOS (iPhone, iPad)
	if strings.Contains(ua, "iphone") || strings.Contains(ua, "ipad") {
		re := regexp.MustCompile(`os (\d+[._]\d+)`)
		if match := re.FindStringSubmatch(ua); len(match) > 1 {
			version := strings.ReplaceAll(match[1], "_", ".")
			return "iOS " + version
		}
		return "iOS"
	}

	return "-"
}

// parseBrowser 解析浏览器
func parseBrowser(ua string) string {
	uaLower := strings.ToLower(ua)

	// Chrome (必须在 Edge 之前检查，因为 Edge 也包含 Chrome)
	if strings.Contains(uaLower, "chrome") && !strings.Contains(uaLower, "edg") {
		re := regexp.MustCompile(`chrome/(\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(uaLower); len(match) > 1 {
			return "Chrome " + match[1]
		}
		return "Chrome"
	}

	// Edge
	if strings.Contains(uaLower, "edg/") {
		re := regexp.MustCompile(`edg/(\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(uaLower); len(match) > 1 {
			return "Edge " + match[1]
		}
		return "Edge"
	}

	// Firefox
	if strings.Contains(uaLower, "firefox") {
		re := regexp.MustCompile(`firefox/(\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(uaLower); len(match) > 1 {
			return "Firefox " + match[1]
		}
		return "Firefox"
	}

	// Safari (不能在 Chrome 之后，且不能包含 Chrome)
	if strings.Contains(uaLower, "safari") && !strings.Contains(uaLower, "chrome") {
		re := regexp.MustCompile(`version/(\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(uaLower); len(match) > 1 {
			return "Safari " + match[1]
		}
		return "Safari"
	}

	// Opera
	if strings.Contains(uaLower, "opera") || strings.Contains(uaLower, "opr/") {
		re := regexp.MustCompile(`(?:opera|opr)/(\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(uaLower); len(match) > 1 {
			return "Opera " + match[1]
		}
		return "Opera"
	}

	// IE
	if strings.Contains(uaLower, "msie") || strings.Contains(uaLower, "trident") {
		re := regexp.MustCompile(`(?:msie |rv:)(\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(uaLower); len(match) > 1 {
			return "IE " + match[1]
		}
		return "IE"
	}

	// 移动端浏览器
	if strings.Contains(uaLower, "micromessenger") {
		re := regexp.MustCompile(`micromessenger/(\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(uaLower); len(match) > 1 {
			return "微信 " + match[1]
		}
		return "微信"
	}

	if strings.Contains(uaLower, "qqbrowser") {
		re := regexp.MustCompile(`qqbrowser/(\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(uaLower); len(match) > 1 {
			return "QQ浏览器 " + match[1]
		}
		return "QQ浏览器"
	}

	if strings.Contains(uaLower, "bidubrowser") {
		re := regexp.MustCompile(`bidubrowser/(\d+(\.\d+)?)`)
		if match := re.FindStringSubmatch(uaLower); len(match) > 1 {
			return "百度浏览器 " + match[1]
		}
		return "百度浏览器"
	}

	return "-"
}