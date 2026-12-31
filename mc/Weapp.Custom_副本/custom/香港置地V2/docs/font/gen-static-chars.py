#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
香港置地V2 静态字清单生成器（Noto Serif SC 字体覆盖对照基线）

用途:
  1. 扫描 custom/香港置地V2 全部"写死文案"字符
     - .wxml  : 可见文本节点 + placeholder 属性（剔除 {{}} 绑定与 <!-- --> 注释）
     - .js/.ts: 字符串字面量（字符串感知的注释剥离；跳过 console.* 行；
                模板串剥 ${} 插值，剥后无 CJK 视为代码结构串丢弃；
                过滤路径/URL/色值/格式串/HTML 片段等代码串）
     - .scss/.wxss: 仅 content: 'xxx' 值（跳过 \\e6xx 图标转义）
  2. 判定"衬线渲染范围": 目录内 scss/wxss 的 font-family 实际使用 'Noto Serif SC'
     （剔除 @font-face 声明块后判定；该目录及其子目录视为衬线范围）
     + 喂入型配置: extra/config/homeConstants.js、centerConstants.js（被 homeV2/centerV2 衬线组件 import）
  3. 与字体字符集快照对比，输出缺口报告 static-chars.md

用法:
  python3 gen-static-chars.py                      # 重新扫描，沿用文档内快照对比
  python3 gen-static-chars.py --font xxx.woff2     # 用真实字体刷新快照

  --font 依赖 fontTools；缺失时自动切到 build-font-subset.sh 创建的 venv
  （默认 /tmp/fontbuild/venv，可用 FONT_PYTHON=/path/to/python3 覆盖）

说明:
  - 本目录(docs/)非构建路由目录，不会随 build 拷入 dist；勿在 gulp watch 运行时编辑本文件
  - 字体源仓库: ssh://git@git.mallcoo.cn:33890/ProjectGroup/Mc_PP.Resource.git (fonts/custom/)
  - 服务器动态下发的文案无法穷举，缺字由 extra.scss 的 'Songti SC'/serif 字体栈逐字回退兜底
"""
import os
import re
import sys
import datetime

MALL_DIR = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT_MD = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'static-chars.md')
FONT_PYTHON = os.environ.get('FONT_PYTHON') or '/tmp/fontbuild/venv/bin/python'


def ensure_fonttools():
    """--font 需要 fontTools：缺依赖时切到 build-font-subset.sh 建的 venv 重跑。"""
    try:
        import fontTools  # noqa: F401
        return
    except ModuleNotFoundError:
        pass
    in_venv = sys.prefix != getattr(sys, 'base_prefix', sys.prefix)
    if not os.environ.get('FONT_BOOTSTRAPPED') and not in_venv and os.access(FONT_PYTHON, os.X_OK):
        env = dict(os.environ, FONT_BOOTSTRAPPED='1')
        os.execve(FONT_PYTHON, [FONT_PYTHON, os.path.abspath(__file__)] + sys.argv[1:], env)
    sys.exit('缺少 fonttools，二选一：\n'
             '  1) pip3 install fonttools brotli\n'
             '  2) 先跑一次 bash custom/香港置地V2/docs/font/build-font-subset.sh 生成 venv，'
             '或用 FONT_PYTHON=/path/to/python3 指定已有环境')

SCAN_EXTS = {'.wxml', '.js', '.ts', '.scss', '.wxss'}
SKIP_DIRS = {'docs', 'node_modules', 'miniprogram_npm', '__pycache__', '.git'}
SERIF_FEED_CONFIGS = ['extra/config/homeConstants.js', 'extra/config/centerConstants.js']

FONT_SNAPSHOT_BEGIN = '<!--FONT-CHARS-BEGIN-->'
FONT_SNAPSHOT_END = '<!--FONT-CHARS-END-->'
SNAPSHOT_NOTE = '快照来源: Mc_PP.Resource fonts/custom/（8 字重子集）'

CJK_RE = r'[\u3400-\u9FFF\uF900-\uFAFF\u3000-\u303F\uFF00-\uFFEF·—…×¥℃−]'
PATHISH = re.compile(r'^[A-Za-z0-9_\-./@~?&=;:+%*\[\]]+$')
STRUCT_STRINGS = {'{}', '[]', '[object Object]', 'null', 'undefined', 'true', 'false'}
PLACEHOLDER_RE = re.compile(r'\{[A-Za-z0-9_]{1,16}\}')   # 运行时占位符 {n} {name}
REGEX_PRECEDERS = set('=([{,;:!?&|~^%*+-<>') | {'return', 'typeof', 'in', 'of', 'case', 'void'}


def classify(ch):
    """返回字符分类: 汉字 / 全角·中文标点 / 半角 / 其他"""
    cp = ord(ch)
    if 0x3400 <= cp <= 0x4DBF or 0x4E00 <= cp <= 0x9FFF or 0xF900 <= cp <= 0xFAFF:
        return '汉字'
    if 0x3000 <= cp <= 0x303F or 0xFF00 <= cp <= 0xFFEF or ch in '·—…―“”‘’×¥℃':
        return '全角·中文标点'
    if 0x20 <= cp < 0x7F:
        return '半角'
    return '其他'


# ---------- JS/TS 字符串提取 ----------

def _ishex(s):
    return bool(s) and all(c in '0123456789abcdefABCDEF' for c in s)


def scan_js_strings(text):
    """字符串感知扫描: 返回 [(行号, 引号类型, 字符串内容)]；注释与正则字面量被剥离"""
    out, i, n, line = [], 0, len(text), 1
    prev_word, prev_ch = '', ''   # 上一个有效字符/词（用于区分 / 除法 与 /正则/）
    while i < n:
        c = text[i]
        if c == '\n':
            line += 1; i += 1
        elif c in ' \t\r':
            i += 1
        elif c == '/' and i + 1 < n and text[i+1] == '/':
            while i < n and text[i] != '\n':
                i += 1
        elif c == '/' and i + 1 < n and text[i+1] == '*':
            i += 2
            while i + 1 < n and not (text[i] == '*' and text[i+1] == '/'):
                if text[i] == '\n':
                    line += 1
                i += 1
            i += 2
        elif c == '/' and (prev_ch in REGEX_PRECEDERS or prev_word in REGEX_PRECEDERS):
            # 正则字面量 /.../flags: 跳过（含字符类与转义）
            i += 1
            in_class = False
            while i < n:
                ch = text[i]
                if ch == '\\':
                    i += 2; continue
                if ch == '[':
                    in_class = True
                elif ch == ']':
                    in_class = False
                elif ch == '/' and not in_class:
                    break
                if ch == '\n':
                    line += 1
                i += 1
            i += 1
            while i < n and text[i].isalpha():   # flags (gi 等)
                i += 1
            prev_ch, prev_word = '/', ''
        elif c in ('"', "'", '`'):
            quote, start_line, buf = c, line, []
            i += 1
            while i < n:
                ch = text[i]
                if ch == '\\' and i + 1 < n:          # 转义序列
                    nxt = text[i+1]
                    if nxt in 'nrtbfv0':               # 控制字符：无显示字符
                        i += 2
                    elif nxt == 'x' and _ishex(text[i+2:i+4]):        # \xNN
                        buf.append(chr(int(text[i+2:i+4], 16))); i += 4
                    elif nxt == 'u' and _ishex(text[i+2:i+6]):        # \uNNNN
                        buf.append(chr(int(text[i+2:i+6], 16))); i += 6
                    else:
                        buf.append(nxt); i += 2
                    continue
                if ch == quote:
                    break
                if ch == '\n':
                    line += 1
                buf.append(ch); i += 1
            i += 1
            out.append((start_line, quote, ''.join(buf)))
            prev_ch, prev_word = quote, ''
        else:
            if c.isalnum() or c in '_$':
                prev_word = (prev_word + c)[-10:] if (prev_word and (prev_word[-1].isalnum() or prev_word[-1] in '_$')) else c
            else:
                prev_word = ''
            prev_ch = c
            i += 1
    return out


def strip_interpolation(literal):
    """模板串: 剥 ${...} 插值。剥后无 CJK/全角 → 整串是代码结构串(URL/setData key/日期)，返回 ''"""
    literal = re.sub(r'\$\{[^{}]*\}', '', literal)   # 第一轮去非嵌套插值
    literal = re.sub(r'\$\{[^{}]*\}', '', literal)   # 第二轮处理嵌套
    literal = literal.replace('${', '')                 # 清掉孤立 ${（无配对 } 的拼接片段）
    return literal if re.search(CJK_RE, literal) else ''


def js_text_filter(literal):
    """过滤代码结构串（路径/URL/色值/格式串/HTML 片段/CSS），保留真文案"""
    if literal in STRUCT_STRINGS:
        return False
    if '://' in literal or literal.startswith(('wx.', 'wx:')):
        return False
    if re.match(r'^#[0-9a-fA-F]{3,8}$', literal):   # 色值
        return False
    if re.search(r'</?[A-Za-z]', literal):           # HTML/富文本片段
        return False
    if re.match(r'^[A-Za-z-]+\s*:[^\u4e00-\u9fff]*$', literal):  # 内联 CSS 'margin:0 0 1em'
        return False
    if PATHISH.match(literal) or literal.isdigit():  # 路径/标识符/setData key/格式串/数字
        return False
    if not re.search(CJK_RE, literal) and not re.search(r'[A-Za-z0-9]', literal):
        return False                                  # 纯 ASCII 符号串('{}'、'%s'、'::' 等)
    return True


def extract_js(text):
    src_lines = text.split('\n')
    keep = []
    for line_no, quote, s in scan_js_strings(text):
        src_line = src_lines[line_no - 1] if line_no - 1 < len(src_lines) else ''
        if re.match(r'\s*console\.', src_line):
            continue
        if quote == '`' and '${' in s:               # 模板插值串
            s = strip_interpolation(s)
        s = PLACEHOLDER_RE.sub('', s)                # 剥运行时占位符 {n}
        if s and js_text_filter(s):
            keep.append(s)
    return ''.join(keep)


# ---------- WXML / SCSS 提取 ----------

def extract_wxml(text):
    text = re.sub(r'<!--[\s\S]*?-->', '', text)
    placeholders = re.findall(r'placeholder="([^"]*)"', text)
    text = re.sub(r'\{\{[\s\S]*?\}\}', '', text)
    text = re.sub(r'<[^>]+>', '', text)
    return text + ''.join(p for p in placeholders if not p.startswith('{{'))


def extract_scss(text):
    vals = re.findall(r'content\s*:\s*[\'"]([^\'"]*)[\'"]', text)
    return ''.join(v for v in vals if not re.match(r'^[\\a-fA-F0-9]+$', v))


# ---------- 衬线范围判定 ----------

def is_serif_style(text):
    body = re.sub(r'@font-face\s*\{[^}]*\}', '', text, flags=re.S)
    return bool(re.search(r'font-family\s*:[^;}]*Noto Serif SC', body))


def walk_files():
    for dirpath, dirnames, filenames in os.walk(MALL_DIR):
        dirnames[:] = [d for d in dirnames if d not in SKIP_DIRS and not d.startswith('.')]
        for fn in filenames:
            if os.path.splitext(fn)[1] in SCAN_EXTS:
                yield os.path.join(dirpath, fn)


def main():
    font_arg = None
    if '--font' in sys.argv:
        font_arg = sys.argv[sys.argv.index('--font') + 1]

    # 1. 衬线范围目录树
    serif_dirs = set()
    all_files = list(walk_files())
    for fp in all_files:
        if os.path.splitext(fp)[1] in ('.scss', '.wxss'):
            try:
                with open(fp, encoding='utf-8', errors='ignore') as f:
                    if is_serif_style(f.read()):
                        serif_dirs.add(os.path.dirname(fp))
            except OSError:
                pass
    serif_feeds = {os.path.normpath(os.path.join(MALL_DIR, p)) for p in SERIF_FEED_CONFIGS}

    def in_serif_scope(relpath):
        fp = os.path.normpath(os.path.join(MALL_DIR, relpath))
        if fp in serif_feeds:
            return True
        d = os.path.dirname(fp)
        while d.startswith(MALL_DIR):
            if d in serif_dirs:
                return True
            d = os.path.dirname(d)
        return False

    # 2. 提取字符（含出处）
    all_chars = {}      # char -> {'all': set(文件), 'serif': set(文件)}
    serif_files, total_files = set(), 0
    for fp in all_files:
        rel = os.path.relpath(fp, MALL_DIR)
        ext = os.path.splitext(fp)[1]
        try:
            with open(fp, encoding='utf-8', errors='ignore') as f:
                text = f.read()
        except OSError:
            continue
        if ext == '.wxml':
            extracted = extract_wxml(text)
        elif ext in ('.js', '.ts'):
            extracted = extract_js(text)
        else:
            extracted = extract_scss(text)
        if not extracted.strip():
            continue
        total_files += 1
        serif = in_serif_scope(rel)
        if serif:
            serif_files.add(rel)
        for ch in extracted:
            if ch.isspace():
                continue
            ent = all_chars.setdefault(ch, {'all': set(), 'serif': set()})
            ent['all'].add(rel)
            if serif:
                ent['serif'].add(rel)

    # 3. 字体快照（--font 刷新 / 沿用文档内）
    snapshot = None
    prev_note = None
    prev_md = ''
    if os.path.exists(OUT_MD):
        with open(OUT_MD, encoding='utf-8') as f:
            prev_md = f.read()
    if font_arg:
        ensure_fonttools()
        if not os.path.exists(font_arg):
            sys.exit('字体文件不存在: %s' % font_arg)
        from fontTools.ttLib import TTFont
        cmap = TTFont(font_arg).getBestCmap()
        snapshot = ''.join(chr(c) for c in sorted(cmap))
    elif prev_md:
        m = re.search(re.escape(FONT_SNAPSHOT_BEGIN) + r'\n([\s\S]*?)\n' + re.escape(FONT_SNAPSHOT_END), prev_md)
        if m:
            snapshot = m.group(1).replace('\n', '')
        note = re.search(r'^## 5\. 字体字符集快照（\d+ 字）\n\n(.+?)。', prev_md, re.M)
        if note:
            prev_note = note.group(1)
    if snapshot is None:
        snapshot = ''

    font_set = set(snapshot)
    serif_chars = sorted((c for c, v in all_chars.items() if v['serif']), key=ord)
    gap_chars = [c for c in serif_chars if c not in font_set]

    # 4. 缺口按目录归组
    by_dir = {}
    for c in gap_chars:
        for rel in all_chars[c]['serif']:
            by_dir.setdefault(rel, set()).add(c)

    def wrap(chars, width=40):
        chars = ''.join(chars)
        return '\n'.join(chars[i:i+width] for i in range(0, len(chars), width)) or '（无）'

    def cat_stats(chars):
        cats = {}
        for c in chars:
            cats[classify(c)] = cats.get(classify(c), 0) + 1
        return '、'.join(f'{k} {v}' for k, v in sorted(cats.items(), key=lambda x: -x[1]))

    today = datetime.date.today().isoformat()
    snapshot_note = prev_note or SNAPSHOT_NOTE
    if font_arg:
        snapshot_note = (f'快照来源: Mc_PP.Resource fonts/custom/ 基线，'
                         f'由 {os.path.basename(font_arg)} 生成（{today}，{len(font_set)} 字）')
    md = f"""# 香港置地V2 静态字清单（Noto Serif SC 字体覆盖对照基线）

> 生成: {today} ｜ 工具: docs/font/gen-static-chars.py（本文件为生成产物，请勿手改）
> 用途: 写死文案字符 vs CDN 字体子集的对照基线，字体子集调整前先 diff 本文件

## 1. 概要

| 项 | 数量 |
|---|---|
| 扫描文件（含有效文案） | {total_files} |
| 衬线范围文件（font-family: 'Noto Serif SC'） | {len(serif_files)} |
| 全量静态字 | {len(all_chars)} 字（{cat_stats(sorted(all_chars))}） |
| 衬线范围静态字 | {len(serif_chars)} 字（{cat_stats(serif_chars)}） |
| **衬线缺口（字体未覆盖）** | **{len(gap_chars)} 字（{cat_stats(gap_chars)}）** |
| 字体快照 | {len(font_set)} 字 |

## 2. 衬线缺口明细（按目录）

> 以下字符会按字体栈逐字回退到 'Songti SC'/serif，与衬线字体混排。
> 重新打字体子集时，把本节字符并入语料即可。

{chr(10).join(f'### {d}（{len(s)} 字）' + chr(10) + wrap(sorted(s)) for d, s in sorted(by_dir.items())) or '（无缺口）'}

## 3. 衬线范围静态字全集（{len(serif_chars)} 字）

{wrap(serif_chars)}

## 4. 全量静态字（{len(all_chars)} 字，含系统字体渲染页面）

{wrap(sorted(all_chars, key=ord))}

## 5. 字体字符集快照（{len(font_set)} 字）

{snapshot_note}。用 `--font 新.woff2` 重新生成本节。

{FONT_SNAPSHOT_BEGIN}
{wrap(sorted(font_set, key=ord))}
{FONT_SNAPSHOT_END}

## 6. 对比方法

```bash
# 重新扫描并生成基线（先看 git diff 了解文案变化，再决定是否重打字体）
python3 custom/香港置地V2/docs/font/gen-static-chars.py

# 回写快照：读新包 cmap，刷新第 5 节快照 / 第 2 节缺口 / 第 1 节统计（只改文档，不改字体）
python3 custom/香港置地V2/docs/font/gen-static-chars.py --font font-out/香港置地V2/NotoSerifSC-Regular.woff2

# 新增文案缺字时重建字体子集（扫描 + 8 字重实例化 + 覆盖校验）
bash custom/香港置地V2/docs/font/build-font-subset.sh
```

- `--font` 依赖 fonttools/brotli：缺失时自动切到 `build-font-subset.sh` 建的 `/tmp/fontbuild/venv`，也可用 `FONT_PYTHON=/path/to/python3` 指定
- 发布链路：拷入 Mc_PP.Resource → push master → 打 `release_YYYYMMDD` tag（正式 CDN 按 tag 发布）→ 刷 CDN 缓存 → 用上面的 `--font` 回写快照
- 衬线范围判定: 目录内 scss/wxss 的 `font-family: 'Noto Serif SC'` 实际使用（剔除 @font-face 块）+ extra/config/homeConstants.js、centerConstants.js（喂入 homeV2/centerV2）
- 字体托管: Mc_PP.Resource 仓库 fonts/custom/（8 字重子集）→ res.mallcoo.net/fonts/custom/
- @font-face 声明: custom/香港置地V2/extra/extra.scss
"""
    with open(OUT_MD, 'w', encoding='utf-8') as f:
        f.write(md)
    print(f'serif 文件 {len(serif_files)} ｜ 全量 {len(all_chars)} 字 ｜ 衬线 {len(serif_chars)} 字 ｜ 缺口 {len(gap_chars)} 字')
    print('已生成:', os.path.relpath(OUT_MD, MALL_DIR))


if __name__ == '__main__':
    main()
