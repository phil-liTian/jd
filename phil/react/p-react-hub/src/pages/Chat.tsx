/*
 * @Author: phil
 * @Date: 2026-01-12 17:00:00
 */
import { useRef } from "react";
import { useChat } from "../hooks/useChat";

interface Message {
  id: string;
  text: string;
  sender: "user" | "bot";
  timestamp: Date;
}

const Chat = () => {
  const initialMessages: Message[] = [
    {
      id: "1",
      text: "您好！我是您的AI助手，有什么我可以帮助您的吗？",
      sender: "bot",
      timestamp: new Date(Date.now() - 300000),
    },
  ];

  const { messages, inputText, isTyping, setInputText, sendMessage, handleKeyPress } = useChat(initialMessages);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  // 格式化时间
  const formatTime = (date: Date) => {
    return date.toLocaleTimeString("zh-CN", {
      hour: "2-digit",
      minute: "2-digit",
    });
  };

  return (
    <div
      style={{
        display: "flex",
        flexDirection: "column",
        height: "100vh",
        background: "linear-gradient(135deg, #667eea 0%, #764ba2 100%)",
        fontFamily:
          '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif',
        maxWidth: "100vw",
        overflow: "hidden",
      }}
    >
      {/* 头部 */}
      <div
        style={{
          background: "rgba(255, 255, 255, 0.1)",
          backdropFilter: "blur(10px)",
          borderBottom: "1px solid rgba(255, 255, 255, 0.2)",
          padding: "12px 16px",
          display: "flex",
          alignItems: "center",
          justifyContent: "space-between",
          minHeight: "60px",
        }}
      >
        <div style={{ display: "flex", alignItems: "center", gap: "12px" }}>
          <div
            style={{
              width: "36px",
              height: "36px",
              borderRadius: "50%",
              background: "linear-gradient(45deg, #ff6b6b, #ffa502)",
              display: "flex",
              alignItems: "center",
              justifyContent: "center",
              boxShadow: "0 4px 15px rgba(255, 107, 107, 0.4)",
              flexShrink: 0,
            }}
          >
            <span style={{ color: "white", fontSize: "18px" }}>🤖</span>
          </div>
          <div>
            <div
              style={{
                fontSize: "16px",
                fontWeight: "600",
                color: "white",
                marginBottom: "2px",
              }}
            >
              AI助手
            </div>
            <div
              style={{
                fontSize: "12px",
                color: "rgba(255, 255, 255, 0.8)",
                display: "flex",
                alignItems: "center",
                gap: "4px",
              }}
            >
              <div
                style={{
                  width: "8px",
                  height: "8px",
                  borderRadius: "50%",
                  backgroundColor: "#4caf50",
                }}
              />
              在线
            </div>
          </div>
        </div>
      </div>

      {/* 消息区域 */}
      <div
        style={{
          flex: 1,
          overflowY: "auto",
          padding: "12px",
          display: "flex",
          flexDirection: "column",
          gap: "12px",
          WebkitOverflowScrolling: "touch",
        }}
      >
        {messages.map((message) => (
          <div
            key={message.id}
            style={{
              display: "flex",
              flexDirection: message.sender === "user" ? "row-reverse" : "row",
              alignItems: "flex-end",
              gap: "8px",
              maxWidth: "100%",
            }}
          >
            {/* 头像 */}
            <div
              style={{
                width: "32px",
                height: "32px",
                borderRadius: "50%",
                background:
                  message.sender === "user"
                    ? "linear-gradient(45deg, #4facfe, #00f2fe)"
                    : "linear-gradient(45deg, #ff6b6b, #ffa502)",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                flexShrink: 0,
                boxShadow: "0 2px 8px rgba(0,0,0,0.1)",
              }}
            >
              <span style={{ color: "white", fontSize: "14px" }}>
                {message.sender === "user" ? "👤" : "🤖"}
              </span>
            </div>

            {/* 消息气泡 */}
            <div
              style={{
                maxWidth: "calc(100% - 48px)",
                display: "flex",
                flexDirection: "column",
                gap: "4px",
              }}
            >
              <div
                style={{
                  background:
                    message.sender === "user"
                      ? "linear-gradient(135deg, #4facfe 0%, #00f2fe 100%)"
                      : "rgba(255, 255, 255, 0.9)",
                  color: message.sender === "user" ? "white" : "#333",
                  padding: "12px 16px",
                  borderRadius:
                    message.sender === "user"
                      ? "18px 18px 4px 18px"
                      : "18px 18px 18px 4px",
                  boxShadow: "0 2px 10px rgba(0,0,0,0.1)",
                  backdropFilter: "blur(10px)",
                  wordBreak: "break-word",
                  lineHeight: "1.5",
                  fontSize: "14px",
                  position: "relative",
                }}
              >
                {message.text}
              </div>
              <div
                style={{
                  fontSize: "10px",
                  color: "rgba(255, 255, 255, 0.7)",
                  textAlign: message.sender === "user" ? "right" : "left",
                  padding: "0 4px",
                }}
              >
                {formatTime(message.timestamp)}
              </div>
            </div>
          </div>
        ))}

        {/* 正在输入指示器 */}
        {isTyping && (
          <div
            style={{
              display: "flex",
              flexDirection: "row",
              alignItems: "flex-end",
              gap: "12px",
            }}
          >
            <div
              style={{
                width: "36px",
                height: "36px",
                borderRadius: "50%",
                background: "linear-gradient(45deg, #ff6b6b, #ffa502)",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                flexShrink: 0,
              }}
            >
              <span style={{ color: "white", fontSize: "16px" }}>🤖</span>
            </div>
            <div
              style={{
                background: "rgba(255, 255, 255, 0.9)",
                padding: "12px 16px",
                borderRadius: "18px 18px 18px 4px",
                boxShadow: "0 2px 10px rgba(0,0,0,0.1)",
              }}
            >
              <div
                style={{ display: "flex", gap: "4px", alignItems: "center" }}
              >
                <div
                  style={{
                    width: "8px",
                    height: "8px",
                    borderRadius: "50%",
                    backgroundColor: "#666",
                    animation: "bounce 1.4s infinite ease-in-out",
                    animationDelay: "0s",
                  }}
                />
                <div
                  style={{
                    width: "8px",
                    height: "8px",
                    borderRadius: "50%",
                    backgroundColor: "#666",
                    animation: "bounce 1.4s infinite ease-in-out",
                    animationDelay: "0.2s",
                  }}
                />
                <div
                  style={{
                    width: "8px",
                    height: "8px",
                    borderRadius: "50%",
                    backgroundColor: "#666",
                    animation: "bounce 1.4s infinite ease-in-out",
                    animationDelay: "0.4s",
                  }}
                />
              </div>
            </div>
          </div>
        )}

        <div ref={messagesEndRef} />
      </div>

      {/* 输入区域 */}
      <div
        style={{
          background: "rgba(255, 255, 255, 0.1)",
          backdropFilter: "blur(10px)",
          borderTop: "1px solid rgba(255, 255, 255, 0.2)",
          padding: "12px 16px",
          display: "flex",
          alignItems: "center",
          gap: "8px",
          minHeight: "60px",
        }}
      >
        <div
          style={{
            flex: 1,
            position: "relative",
          }}
        >
          <input
            type="text"
            value={inputText}
            onChange={(e) => setInputText(e.target.value)}
            onKeyPress={handleKeyPress}
            placeholder="输入您的问题..."
            style={{
              width: "100%",
              padding: "10px 30px 10px 14px",
              borderRadius: "24px",
              border: "1px solid rgba(255, 255, 255, 0.3)",
              background: "rgba(255, 255, 255, 0.1)",
              color: "white",
              fontSize: "16px",
              outline: "none",
              WebkitAppearance: "none",
            }}
          />
        </div>

        <button
          onClick={sendMessage}
          disabled={!inputText.trim() || isTyping}
          style={{
            background:
              inputText.trim() && !isTyping
                ? "linear-gradient(45deg, #4facfe, #00f2fe)"
                : "rgba(255, 255, 255, 0.2)",
            border: "none",
            borderRadius: "50%",
            width: "36px",
            height: "36px",
            display: "flex",
            alignItems: "center",
            justifyContent: "center",
            cursor: inputText.trim() && !isTyping ? "pointer" : "not-allowed",
            color: "white",
            flexShrink: 0,
          }}
        >
          <span style={{ fontSize: "16px" }}>➤</span>
        </button>
      </div>

      {/* CSS动画 */}
      <style>{`
        @keyframes bounce {
          0%, 80%, 100% {
            transform: scale(0);
          }
          40% {
            transform: scale(1);
          }
        }
        
        /* 滚动条样式 */
        ::-webkit-scrollbar {
          width: 4px;
        }
        
        ::-webkit-scrollbar-track {
          background: rgba(255, 255, 255, 0.1);
          border-radius: 2px;
        }
        
        ::-webkit-scrollbar-thumb {
          background: rgba(255, 255, 255, 0.3);
          border-radius: 2px;
        }
        
        ::-webkit-scrollbar-thumb:hover {
          background: rgba(255, 255, 255, 0.5);
        }
        
        /* 移动端优化 */
        @media (max-width: 768px) {
          .chat-container {
            font-size: 14px;
          }
        }
        
        /* 防止iOS上的缩放 */
        input[type="text"] {
          font-size: 16px !important;
        }
        
        /* 改善触摸体验 */
        * {
          -webkit-tap-highlight-color: transparent;
        }
      `}</style>
    </div>
  );
};

export default Chat;
