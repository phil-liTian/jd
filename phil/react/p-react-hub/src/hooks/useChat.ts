/*
 * @Author: phil
 * @Date: 2026-01-12 17:30:00
 */
import { useState, useRef, useEffect } from 'react';
import { requestChat } from '../service/request/chat';

interface ChatMessage {
  id: string;
  text: string;
  sender: 'user' | 'bot';
  timestamp: Date;
}

interface UseChatReturn {
  messages: ChatMessage[];
  inputText: string;
  isTyping: boolean;
  setInputText: (text: string) => void;
  sendMessage: () => void;
  handleKeyPress: (e: React.KeyboardEvent) => void;
}

export const useChat = (initialMessages: ChatMessage[] = []): UseChatReturn => {
  const [messages, setMessages] = useState<ChatMessage[]>(initialMessages);
  const [inputText, setInputText] = useState('');
  const [isTyping, setIsTyping] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  // 自动滚动到底部
  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  // 获取AI回复
  const getAIResponse = async (userMessage: string) => {
    setIsTyping(true);
    
    try {
      const response = await requestChat(userMessage);
      console.log('response', response);
      
      
      const aiMessage: ChatMessage = {
        id: Date.now().toString(),
        text: response.message,
        sender: 'bot',
        timestamp: new Date(),
      };
      
      setMessages(prev => [...prev, aiMessage]);
    } catch (error) {
      console.error('获取AI回复失败:', error);
      
      const errorMessage: ChatMessage = {
        id: Date.now().toString(),
        text: '抱歉，我遇到了一些问题，请稍后再试。',
        sender: 'bot',
        timestamp: new Date(),
      };
      
      setMessages(prev => [...prev, errorMessage]);
    } finally {
      setIsTyping(false);
    }
  };

  // 处理发送消息
  const sendMessage = () => {
    if (!inputText.trim()) return;

    const userMessage: ChatMessage = {
      id: Date.now().toString(),
      text: inputText,
      sender: 'user',
      timestamp: new Date(),
    };

    setMessages(prev => [...prev, userMessage]);
    setInputText('');

    // 获取AI回复
    getAIResponse(inputText);
  };

  // 处理键盘事件
  const handleKeyPress = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      sendMessage();
    }
  };

  return {
    messages,
    inputText,
    isTyping,
    setInputText,
    sendMessage,
    handleKeyPress,
  };
};

export default useChat;