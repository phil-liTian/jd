#!/usr/bin/env python3
"""
Excel订单解析器 - 自然语言到MCP协议转换器
将用户的自然语言需求转换为标准化的MCP协议请求
"""

import re
import json
from typing import Dict, List, Optional, Any
from dataclasses import dataclass
from enum import Enum


class FieldType(Enum):
    """字段类型枚举"""
    ORDER_NUMBER = "order_number"
    AMOUNT = "amount"
    DATE = "date"
    CUSTOMER = "customer"
    PRODUCT = "product"


@dataclass
class ValidationRule:
    """校验规则"""
    field: str
    rule_type: str
    parameters: Dict[str, Any]


@dataclass
class MCPRequest:
    """MCP标准化请求"""
    action: str
    parameters: Dict[str, Any]


class NaturalLanguageParser:
    """自然语言需求解析器"""
    
    # 关键词映射表
    FIELD_KEYWORDS = {
        FieldType.ORDER_NUMBER: [
            "订单号", "订单编号", "订单号码", "编号", "单号", "订单ID", "order_id", "order_number"
        ],
        FieldType.AMOUNT: [
            "金额", "价格", "总价", "订单金额", "amount", "price", "total", "费用"
        ],
        FieldType.DATE: [
            "日期", "时间", "下单时间", "订单日期", "date", "time", "下单日期"
        ],
        FieldType.CUSTOMER: [
            "客户", "顾客", "用户", "买家", "customer", "client", "user"
        ],
        FieldType.PRODUCT: [
            "商品", "产品", "货物", "item", "product", "goods"
        ]
    }
    
    VALIDATION_KEYWORDS = {
        "format": ["格式", "校验", "检查", "验证", "规范"],
        "range": ["范围", "区间", "最小", "最大", "限制"],
        "required": ["必填", "必须", "必要", "完整"],
        "unique": ["唯一", "重复", "冲突"]
    }
    
    def __init__(self):
        self.business_context = "订单数据解析"
    
    def parse_user_request(self, user_input: str, file_path: Optional[str] = None) -> MCPRequest:
        """
        解析用户自然语言请求
        
        Args:
            user_input: 用户输入的自然语言
            file_path: Excel文件路径（可选）
            
        Returns:
            MCP标准化请求对象
        """
        # 提取字段需求
        required_fields = self._extract_fields(user_input)
        
        # 提取校验规则
        validation_rules = self._extract_validation_rules(user_input)
        
        # 提取业务场景
        business_context = self._extract_business_context(user_input)
        
        # 构建MCP请求
        return self._build_mcp_request(
            file_path=file_path or "待指定文件路径",
            fields=required_fields,
            validation_rules=validation_rules,
            business_context=business_context
        )
    
    def _extract_fields(self, text: str) -> List[FieldType]:
        """提取用户需要的字段"""
        required_fields = []
        
        for field_type, keywords in self.FIELD_KEYWORDS.items():
            for keyword in keywords:
                if any(word in text for word in [keyword, keyword.lower()]):
                    if field_type not in required_fields:
                        required_fields.append(field_type)
                    break
        
        # 如果没有明确指定字段，默认提取常用字段
        if not required_fields:
            required_fields = [FieldType.ORDER_NUMBER, FieldType.AMOUNT]
        
        return required_fields
    
    def _extract_validation_rules(self, text: str) -> List[ValidationRule]:
        """提取校验规则"""
        rules = []
        
        # 格式校验
        if any(word in text for word in self.VALIDATION_KEYWORDS["format"]):
            rules.append(ValidationRule(
                field="all",
                rule_type="format_validation",
                parameters={"enabled": True}
            ))
        
        # 必填字段校验
        if any(word in text for word in self.VALIDATION_KEYWORDS["required"]):
            rules.append(ValidationRule(
                field="all",
                rule_type="required_fields",
                parameters={"fields": ["order_number", "amount"]}
            ))
        
        # 唯一性校验
        if any(word in text for word in self.VALIDATION_KEYWORDS["unique"]):
            rules.append(ValidationRule(
                field="order_number",
                rule_type="unique_values",
                parameters={"enabled": True}
            ))
        
        # 金额范围校验
        if FieldType.AMOUNT in self._extract_fields(text):
            rules.append(ValidationRule(
                field="amount",
                rule_type="numeric_range",
                parameters={"min": 0, "max": 1000000}
            ))
        
        return rules
    
    def _extract_business_context(self, text: str) -> str:
        """提取业务场景"""
        if "订单" in text:
            return "订单数据解析与校验"
        elif "销售" in text:
            return "销售数据提取"
        elif "财务" in text:
            return "财务数据核对"
        else:
            return "Excel数据解析"
    
    def _build_mcp_request(self, file_path: str, fields: List[FieldType], 
                          validation_rules: List[ValidationRule], 
                          business_context: str) -> MCPRequest:
        """构建MCP标准化请求"""
        
        # 字段映射
        field_mapping = {}
        for field in fields:
            field_mapping[field.value] = self._get_default_column_name(field)
        
        # 校验规则转换
        validation_dict = {}
        for rule in validation_rules:
            if rule.rule_type not in validation_dict:
                validation_dict[rule.rule_type] = rule.parameters
        
        parameters = {
            "file_path": file_path,
            "field_mapping": field_mapping,
            "validation_rules": validation_dict,
            "business_context": business_context,
            "output_format": "structured",
            "include_errors": True,
            "format_numbers": True,
            "date_format": "YYYY-MM-DD"
        }
        
        return MCPRequest(
            action="parse_order_excel",
            parameters=parameters
        )
    
    def _get_default_column_name(self, field_type: FieldType) -> str:
        """获取字段默认列名"""
        default_names = {
            FieldType.ORDER_NUMBER: ["订单号", "订单编号", "编号"],
            FieldType.AMOUNT: ["金额", "订单金额", "总价"],
            FieldType.DATE: ["日期", "下单日期", "时间"],
            FieldType.CUSTOMER: ["客户", "客户姓名", "顾客"],
            FieldType.PRODUCT: ["商品", "产品名称", "货物"]
        }
        
        # 返回第一个匹配的中文名称
        for name in default_names.get(field_type, []):
            return name
        
        return field_type.value


class ResponseFormatter:
    """MCP响应结果美化器"""
    
    def format_response(self, mcp_response: Dict[str, Any]) -> str:
        """
        美化MCP响应结果
        
        Args:
            mcp_response: MCP工具返回的原始响应
            
        Returns:
            用户友好的格式化结果
        """
        if mcp_response.get("status") == "error":
            return self._format_error_response(mcp_response)
        else:
            return self._format_success_response(mcp_response)
    
    def _format_success_response(self, response: Dict[str, Any]) -> str:
        """格式化成功响应"""
        data = response.get("data", {})
        
        output_lines = ["📊 Excel订单解析结果", "=" * 30, ""]
        
        # 统计信息
        total_orders = data.get("total_orders", 0)
        valid_orders = data.get("valid_orders", 0)
        invalid_orders = data.get("invalid_orders", 0)
        
        output_lines.append(f"📈 订单统计：")
        output_lines.append(f"  总订单数：{total_orders}")
        output_lines.append(f"  有效订单：{valid_orders}")
        output_lines.append(f"  无效订单：{invalid_orders}")
        output_lines.append("")
        
        # 订单详情
        orders = data.get("orders", [])
        if orders:
            output_lines.append("📋 订单详情：")
            for i, order in enumerate(orders[:5]):  # 显示前5个订单
                output_lines.append(f"  订单{i+1}：")
                for key, value in order.items():
                    if key == "amount" and isinstance(value, (int, float)):
                        output_lines.append(f"    {key}：¥{value:.2f}")
                    else:
                        output_lines.append(f"    {key}：{value}")
                output_lines.append("")
        
        # 错误信息
        validation_errors = data.get("validation_errors", [])
        if validation_errors:
            output_lines.append("⚠️  校验警告：")
            for error in validation_errors:
                user_friendly_error = self._convert_error_message(error)
                output_lines.append(f"  • {user_friendly_error}")
            output_lines.append("")
        
        # 处理时间
        processing_time = response.get("metadata", {}).get("processing_time")
        if processing_time:
            output_lines.append(f"⏱️  处理时间：{processing_time}秒")
        
        return "\n".join(output_lines)
    
    def _format_error_response(self, response: Dict[str, Any]) -> str:
        """格式化错误响应"""
        error_message = response.get("error", "未知错误")
        
        output_lines = ["❌ Excel解析失败", "=" * 20, ""]
        output_lines.append(f"错误信息：{error_message}")
        
        # 提供解决方案
        if "文件" in error_message:
            output_lines.append("💡 建议：请检查文件路径是否正确，文件是否存在")
        elif "格式" in error_message:
            output_lines.append("💡 建议：请确保Excel文件格式正确，列名清晰")
        elif "权限" in error_message:
            output_lines.append("💡 建议：请检查文件访问权限")
        else:
            output_lines.append("💡 建议：请检查Excel文件内容和格式")
        
        return "\n".join(output_lines)
    
    def _convert_error_message(self, technical_error: str) -> str:
        """将技术性错误转换为用户友好的提示"""
        error_mappings = {
            "订单号格式错误": "订单号格式不正确，请检查是否包含特殊字符",
            "金额超出范围": "订单金额超出合理范围，请核实数据准确性",
            "日期格式无效": "日期格式不正确，请使用YYYY-MM-DD格式",
            "必填字段缺失": "缺少必要的订单信息，请补充完整数据",
            "订单号重复": "存在重复的订单号，请检查数据唯一性"
        }
        
        for tech_error, user_friendly in error_mappings.items():
            if tech_error in technical_error:
                return user_friendly
        
        return technical_error


# 主要功能函数
def parse_order_excel(user_input: str, file_path: Optional[str] = None) -> MCPRequest:
    """
    主要入口函数：解析用户自然语言请求
    
    Args:
        user_input: 用户自然语言输入
        file_path: Excel文件路径
        
    Returns:
        MCP标准化请求
    """
    parser = NaturalLanguageParser()
    return parser.parse_user_request(user_input, file_path)


def format_mcp_response(mcp_response: Dict[str, Any]) -> str:
    """
    格式化MCP响应结果
    
    Args:
        mcp_response: MCP工具返回的响应
        
    Returns:
        用户友好的格式化结果
    """
    formatter = ResponseFormatter()
    return formatter.format_response(mcp_response)


# 测试函数
def test_parser():
    """测试解析器功能"""
    test_cases = [
        "帮我解析这份订单Excel，提取订单号、金额，校验格式",
        "请分析这个订单表格，检查订单编号是否正确",
        "提取Excel中的订单信息，验证金额格式"
    ]
    
    parser = NaturalLanguageParser()
    
    for test_input in test_cases:
        print(f"输入：{test_input}")
        result = parser.parse_user_request(test_input)
        print(f"解析结果：{json.dumps(result.parameters, ensure_ascii=False, indent=2)}")
        print("-" * 50)


if __name__ == "__main__":
    test_parser()