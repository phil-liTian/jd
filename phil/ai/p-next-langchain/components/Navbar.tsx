/*
 * @Author: phil
 * @Date: 2026-05-12 17:58:20
 */
'use client';

import { useState, useEffect } from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { MessageSquare, Bot, Search, FileText, Menu, X, ExternalLink, ArrowRight, ArrowUp } from 'lucide-react';

const navItems = [
  { href: '/', label: '聊天', icon: MessageSquare },
  { href: '/agents', label: 'Agent', icon: Bot },
  { href: '/retrieval', label: 'RAG', icon: Search },
  { href: '/structured_output', label: '结构化', icon: FileText },
];

export function Navbar() {
  const pathname = usePathname();
  const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);

  return (
    <nav className="fixed top-0 left-0 right-0 z-50 bg-white border-b shadow-sm">
      <div className="container mx-auto px-4">
        <div className="flex items-center justify-between h-16">
          {/* Logo */}
          <Link href="/" className="text-xl font-bold text-gray-900">
            Next.js + LangChain
          </Link>

          {/* Desktop Navigation */}
         <div className="hidden md:flex items-center gap-2">
           {navItems.map((item) => {
             const Icon = item.icon;
             const isActive = pathname === item.href;
             return (
               <Link
                 key={item.href}
                 href={item.href}
                 className={`flex items-center gap-2 px-3 py-2 rounded-lg text-sm font-medium transition-colors ${
                   isActive
                     ? 'bg-blue-50 text-blue-600'
                     : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'
                 }`}
               >
                 <Icon className="w-4 h-4" />
                 {item.label}
               </Link>
             );
           })}
           {/* AI GUI Agent 入口 - 带强指引 */}
           <a
             href="https://starchase.xyz/gui-agent/"
             target="_blank"
             rel="noopener noreferrer"
             className="relative flex items-center gap-2 px-3 py-2 rounded-lg text-sm font-medium bg-gradient-to-r from-purple-500 to-blue-500 text-white hover:from-purple-600 hover:to-blue-600 transition-all duration-300 shadow-lg hover:shadow-xl animate-pulse"
           >
             <Bot className="w-4 h-4" />
             AI GUI Agent
             <ExternalLink className="w-3 h-3" />
             {/* 动态箭头引导 */}
             <div className="absolute -translate-y-1/2" style={{ right: '45%', bottom: '-50px' }}>
               <ArrowUp className="w-6 h-6 text-purple-500 animate-bounce transform rotate-[135deg]" />
             </div>
           </a>
         </div>

          {/* Mobile Menu Button */}
          <button
            className="md:hidden p-2 rounded-lg text-gray-600 hover:bg-gray-100"
            onClick={() => setIsMobileMenuOpen(!isMobileMenuOpen)}
            aria-label="Toggle menu"
          >
            {isMobileMenuOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
          </button>
        </div>
      </div>

      {/* Mobile Navigation */}
      {isMobileMenuOpen && (
        <div className="md:hidden border-t bg-white">
          <div className="container mx-auto px-4 py-3">
            <div className="flex flex-col gap-2">
              {navItems.map((item) => {
                const Icon = item.icon;
                const isActive = pathname === item.href;
                return (
                  <Link
                    key={item.href}
                    href={item.href}
                    onClick={() => setIsMobileMenuOpen(false)}
                    className={`flex items-center gap-3 px-4 py-3 rounded-lg text-base font-medium transition-colors ${
                      isActive
                        ? 'bg-blue-50 text-blue-600'
                        : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'
                    }`}
                  >
                    <Icon className="w-5 h-5" />
                    {item.label}
                  </Link>
                );
              })}
              {/* AI GUI Agent 入口 - 移动端 */}
              <a
                href="https://starchase.xyz/gui-agent/"
                target="_blank"
                rel="noopener noreferrer"
                className="flex items-center gap-3 px-4 py-3 rounded-lg text-base font-medium bg-gradient-to-r from-purple-500 to-blue-500 text-white animate-pulse"
              >
                <Bot className="w-5 h-5" />
                AI GUI Agent (新体验)
                <ExternalLink className="w-4 h-4" />
                <ArrowRight className="w-5 h-5 text-white animate-bounce" />
              </a>
            </div>
          </div>
        </div>
      )}
    </nav>
  );
}