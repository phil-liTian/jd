from dataclasses import dataclass


@dataclass
class ToolResult:
    content: str
    is_error: bool
