#!/usr/bin/env python3
"""
车辆绑定信息查询脚本

功能：通过 API 查询用户的车辆绑定信息，用于分析绑车现状

API 文档：
- 端点: https://m.mallcoo.cn/api/park/UserQuery/GetUserBindCarInfo
- 方法: POST
- 必需参数: MallID（项目ID）、UID（用户ID）或 Mobile（用户手机号，二选一）
- 可选参数: mpsession（会话标识）
"""

import argparse
import json
import sys
import requests


def get_vehicle_binding(mall_id: int, uid: str = None, mobile: str = None, 
                        mpsession: str = None,
                        api_url: str = "https://m.mallcoo.cn/api/park/UserQuery/GetUserBindCarInfo"):
    """
    获取车辆绑定信息
    
    参数:
        mall_id: 项目ID（必需）
        uid: 用户ID（与 mobile 二选一）
        mobile: 用户手机号（与 uid 二选一）
        mpsession: 会话标识（可选，通过 cookie 传递）
        api_url: API 地址（默认: https://m-t.mallcoo.cn/api/park/UserQuery/GetUserBindCarInfo）
    
    返回:
        车辆绑定信息列表
    """
    # 参数校验
    if not uid and not mobile:
        raise ValueError("必须提供 UID 或 Mobile 其中之一")
    
    # 构建请求体
    payload = {
        "MallID": mall_id,
        "UID": uid if uid else "",
        "Mobile": mobile if mobile else ""
    }
    
    # 构建 headers
    headers = {
        "Content-Type": "application/json"
    }
    
    # 如果提供了 mpsession，添加到 cookie
    if mpsession:
        headers["Cookie"] = f"mp_session={mpsession}"
    
    try:
        response = requests.post(api_url, json=payload, headers=headers, timeout=30)
        
        # 检查HTTP状态码
        if response.status_code >= 400:
            raise Exception(f"HTTP请求失败: 状态码 {response.status_code}, 响应内容: {response.text}")
        
        data = response.json()
        
        # 检查业务错误码（m=1 表示成功）
        if data.get("m") != 1:
            error_msg = data.get("e", "未知错误")
            raise Exception(f"API业务错误: {error_msg}")
        
        # 提取绑车信息
        binding_data = data.get("d", {})
        bind_car_list = binding_data.get("BindCarInfo", [])
        bind_car_setting = binding_data.get("BindCarSetting", {})
        
        # 输出绑车信息
        result = {
            "success": True,
            "query_params": {
                "mall_id": mall_id,
                "uid": uid,
                "mobile": mobile
            },
            "auth_used": "mpsession" if mpsession else "无",
            "binding_summary": {
                "total_bind_count": len(bind_car_list),
                "bind_car_number": binding_data.get("BindCarNumber", 0),
                "bind_car_setting": {
                    "bind_car_count": bind_car_setting.get("BindCarCount", 0),
                    "number_limited": bind_car_setting.get("NumberLimited", 0),
                    "limit_type": bind_car_setting.get("LimitType", 0),
                    "day_count_limited": bind_car_setting.get("DayCountLimited", 0),
                    "surplus_times_of_month": bind_car_setting.get("SurplusTimesOfMonth", 0)
                },
                "is_support_no_pwd_pay": binding_data.get("IsSupportNoPwdPay", False),
                "is_support_rights_pay": binding_data.get("IsSupportRightsPay", False),
                "auth_channels": binding_data.get("AuthChannels", [])
            },
            "bind_car_list": bind_car_list
        }
        
        print(json.dumps(result, ensure_ascii=False, indent=2))
        
    except requests.exceptions.RequestException as e:
        print(json.dumps({
            "success": False,
            "error": f"网络请求失败: {str(e)}"
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)
    except Exception as e:
        print(json.dumps({
            "success": False,
            "error": f"获取绑车信息失败: {str(e)}"
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)


def main():
    parser = argparse.ArgumentParser(description="查询用户车辆绑定信息")
    
    # 必需参数
    parser.add_argument("--mall_id", required=True, type=int, help="项目ID（必需）")
    
    # 二选一参数
    parser.add_argument("--uid", type=str, help="用户ID（与 mobile 二选一）")
    parser.add_argument("--mobile", type=str, help="用户手机号（与 uid 二选一）")
    
    # 可选参数
    parser.add_argument("--mpsession", help="会话标识（可选，通过 header 的 cookie 传递）")
    
    # API 地址（可选，有默认值）
    parser.add_argument("--api_url", 
                        default="https://m-t.mallcoo.cn/api/park/UserQuery/GetUserBindCarInfo",
                        help="API 地址（默认: https://m-t.mallcoo.cn/api/park/UserQuery/GetUserBindCarInfo）")
    
    args = parser.parse_args()
    
    get_vehicle_binding(
        mall_id=args.mall_id,
        uid=args.uid,
        mobile=args.mobile,
        mpsession=args.mpsession,
        api_url=args.api_url
    )


if __name__ == "__main__":
    main()
