#!/usr/bin/env node

import { Server } from "@modelcontextprotocol/sdk/server/index.js";
import { StdioServerTransport } from "@modelcontextprotocol/sdk/server/stdio.js";
import {
  CallToolRequestSchema,
  ListToolsRequestSchema,
} from "@modelcontextprotocol/sdk/types.js";

const server = new Server(
  {
    name: "chinese-name-generator",
    version: "1.0.0",
  },
  {
    capabilities: {
      tools: {},
    },
  }
);

server.setRequestHandler(ListToolsRequestSchema, async () => {
  return {
    tools: [
      {
        name: "generate_chinese_name",
        description:
          "Generate Chinese names based on specified parameters. Supports both single-character and double-character given names. Uses traditional Chinese naming conventions and considers the Five Elements (Wu Xing) based on birth time.",
        inputSchema: {
          type: "object",
          properties: {
            gender: {
              type: "string",
              enum: ["male", "female", "any"],
              description:
                "Gender preference for the name. 'male' for masculine names, 'female' for feminine names, 'any' for gender-neutral or mixed names",
            },
            surname: {
              type: "string",
              description:
                "The family name (surname) to use. If not provided, a random common Chinese surname will be selected. Can be one or two characters.",
            },
            birth_date: {
              type: "string",
              description:
                "Birth date in YYYY-MM-DD format. Used to calculate the Five Elements (Wu Xing) for more meaningful name suggestions based on traditional Chinese naming practices. Example: '2026-01-06'",
            },
            name_length: {
              type: "number",
              enum: [1, 2],
              description:
                "Number of characters in the given name (not counting surname). 1 for single-character names, 2 for double-character names. Defaults to 2 for more variety.",
            },
            count: {
              type: "number",
              minimum: 1,
              maximum: 10,
              description:
                "Number of name suggestions to generate. Default is 3, maximum is 10.",
            },
            include_pinyin: {
              type: "boolean",
              description:
                "Whether to include Pinyin pronunciation for each character. Default is true.",
            },
            include_meaning: {
              type: "boolean",
              description:
                "Whether to include the meaning of each character. Default is true.",
            },
          },
          required: ["gender"],
        },
      },
      {
        name: "get_five_elements",
        description:
          "Calculate the Five Elements (Wu Xing - Metal, Wood, Water, Fire, Earth) for a given birth date. Used in traditional Chinese naming to select characters that complement or balance the person's elemental disposition.",
        inputSchema: {
          type: "object",
          properties: {
            birth_date: {
              type: "string",
              pattern: "^\\d{4}-\\d{2}-\\d{2}$",
              description:
                "Birth date in YYYY-MM-DD format. Example: '2026-01-06'",
            },
          },
          required: ["birth_date"],
        },
      },
    ],
  };
});

server.setRequestHandler(CallToolRequestSchema, async (request) => {
  const { name, arguments: args } = request.params;

  try {
    if (name === "generate_chinese_name") {
      return await generateChineseName(args);
    } else if (name === "get_five_elements") {
      return await getFiveElements(args);
    } else {
      throw new Error(`Unknown tool: ${name}`);
    }
  } catch (error) {
    const errorMessage =
      error instanceof Error ? error.message : "Unknown error occurred";
    return {
      content: [
        {
          type: "text",
          text: JSON.stringify({ error: errorMessage }, null, 2),
        },
      ],
      isError: true,
    };
  }
});

async function generateChineseName(args: any) {
  const {
    gender = "any",
    surname,
    birth_date,
    name_length = 2,
    count = 3,
    include_pinyin = true,
    include_meaning = true,
  } = args;

  const selectedSurname = surname || getRandomSurname();
  const fiveElements = birth_date ? calculateFiveElements(birth_date) : null;

  const names: any[] = [];

    for (let i = 0; i < Math.min(count, 10); i++) {
    const givenName = generateGivenName(gender, name_length);
    const fullName = `${selectedSurname}${givenName}`;

    const nameInfo: any = {
      name: fullName,
      surname: selectedSurname,
      given_name: givenName,
    };

    if (include_pinyin) {
      nameInfo.pinyin = toPinyin(fullName);
    }

    if (include_meaning) {
      nameInfo.meaning = getMeaning(givenName);
    }

    if (fiveElements) {
      nameInfo.recommended_elements = fiveElements.missing_elements;
      nameInfo.elements_balance = fiveElements.balance;
    }

    names.push(nameInfo);
  }

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          success: true,
          names,
          metadata: {
            gender,
            surname: selectedSurname,
            birth_date,
            name_length,
            five_elements: fiveElements,
          },
        }),
      },
    ],
  };
}

async function getFiveElements(args: any) {
  const { birth_date } = args;
  const elements = calculateFiveElements(birth_date);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          success: true,
          birth_date,
          elements: {
            year: elements.year,
            month: elements.month,
            day: elements.day,
            balance: elements.balance,
            missing_elements: elements.missing_elements,
            dominant_element: elements.dominant_element,
          },
          recommendations: elements.recommendations,
        }),
      },
    ],
  };
}

const COMMON_SURNAMES = [
  "王",
  "李",
  "张",
  "刘",
  "陈",
  "杨",
  "赵",
  "黄",
  "周",
  "吴",
  "徐",
  "孙",
  "胡",
  "朱",
  "高",
  "林",
  "何",
  "郭",
  "马",
  "罗",
];

const MALE_NAMES = [
  { char: "伟", pinyin: "wěi", meaning: "伟大, 壮丽" },
  { char: "强", pinyin: "qiáng", meaning: "坚强, 强大" },
  { char: "磊", pinyin: "lěi", meaning: "光明磊落, 坦荡" },
  { char: "明", pinyin: "míng", meaning: "光明, 明亮" },
  { char: "刚", pinyin: "gāng", meaning: "刚毅, 坚强" },
  { char: "勇", pinyin: "yǒng", meaning: "勇敢, 英勇" },
  { char: "超", pinyin: "chāo", meaning: "超越, 超群" },
  { char: "浩", pinyin: "hào", meaning: "浩大, 广阔" },
  { char: "涛", pinyin: "tāo", meaning: "波涛, 壮阔" },
  { char: "博", pinyin: "bó", meaning: "博大, 广博" },
  { char: "远", pinyin: "yuǎn", meaning: "远大, 远方" },
  { char: "杰", pinyin: "jié", meaning: "杰出, 优秀" },
  { char: "俊", pinyin: "jùn", meaning: "俊秀, 英俊" },
  { char: "宇", pinyin: "yǔ", meaning: "宇宙, 气宇" },
  { char: "恒", pinyin: "héng", meaning: "永恒, 持久" },
  { char: "睿", pinyin: "ruì", meaning: "睿智, 聪明" },
  { char: "泽", pinyin: "zé", meaning: "恩泽, 润泽" },
  { char: "凯", pinyin: "kǎi", meaning: "胜利, 凯旋" },
  { char: "震", pinyin: "zhèn", meaning: "震动, 威震" },
  { char: "毅", pinyin: "yì", meaning: "坚毅, 毅力" },
];

const FEMALE_NAMES = [
  { char: "婷", pinyin: "tíng", meaning: "亭亭玉立, 美好" },
  { char: "静", pinyin: "jìng", meaning: "安静, 宁静" },
  { char: "秀", pinyin: "xiù", meaning: "秀丽, 优秀" },
  { char: "美", pinyin: "měi", meaning: "美丽, 美好" },
  { char: "雅", pinyin: "yǎ", meaning: "优雅, 高雅" },
  { char: "慧", pinyin: "huì", meaning: "智慧, 聪慧" },
  { char: "芳", pinyin: "fāng", meaning: "芬芳, 美好" },
  { char: "萍", pinyin: "píng", meaning: "萍水相逢, 自然" },
  { char: "燕", pinyin: "yàn", meaning: "燕子, 轻盈" },
  { char: "玲", pinyin: "líng", meaning: "玲珑, 精致" },
  { char: "雪", pinyin: "xuě", meaning: "雪白, 纯洁" },
  { char: "梅", pinyin: "méi", meaning: "梅花, 高洁" },
  { char: "兰", pinyin: "lán", meaning: "兰花, 高雅" },
  { char: "月", pinyin: "yuè", meaning: "月亮, 温柔" },
  { char: "菲", pinyin: "fēi", meaning: "芳菲, 美好" },
  { char: "瑶", pinyin: "yáo", meaning: "美玉, 珍贵" },
  { char: "颖", pinyin: "yǐng", meaning: "聪颖, 颖悟" },
  { char: "悦", pinyin: "yuè", meaning: "愉悦, 喜欢" },
  { char: "宁", pinyin: "níng", meaning: "安宁, 宁静" },
  { char: "琳", pinyin: "lín", meaning: "美玉, 珍贵" },
];

const NEUTRAL_NAMES = [
  { char: "安", pinyin: "ān", meaning: "平安, 安全" },
  { char: "平", pinyin: "píng", meaning: "平和, 平安" },
  { char: "嘉", pinyin: "jiā", meaning: "嘉奖, 美好" },
  { char: "和", pinyin: "hé", meaning: "和谐, 和睦" },
  { char: "然", pinyin: "rán", meaning: "自然, 淡然" },
  { char: "晨", pinyin: "chén", meaning: "早晨, 清晨" },
  { char: "希", pinyin: "xī", meaning: "希望, 稀有" },
  { char: "乐", pinyin: "lè", meaning: "快乐, 喜乐" },
  { char: "欣", pinyin: "xīn", meaning: "欣喜, 欣赏" },
  { char: "思", pinyin: "sī", meaning: "思考, 思念" },
];

const FIVE_ELEMENTS = ["金", "木", "水", "火", "土"];

function getRandomSurname(): string {
  const index = Math.floor(Math.random() * COMMON_SURNAMES.length);
  return COMMON_SURNAMES[index];
}

function generateGivenName(
  gender: string,
  length: number
): string {
  let namePool: any[];

  if (gender === "male") {
    namePool = [...MALE_NAMES, ...NEUTRAL_NAMES];
  } else if (gender === "female") {
    namePool = [...FEMALE_NAMES, ...NEUTRAL_NAMES];
  } else {
    namePool = [...MALE_NAMES, ...FEMALE_NAMES, ...NEUTRAL_NAMES];
  }

  let name = "";
  for (let i = 0; i < length; i++) {
    const index = Math.floor(Math.random() * namePool.length);
    name += namePool[index].char;
  }

  return name;
}

function toPinyin(text: string): string {
  const allNames = [...MALE_NAMES, ...FEMALE_NAMES, ...NEUTRAL_NAMES];
  let pinyin = "";

  for (const char of text) {
    const match = allNames.find((n) => n.char === char);
    if (match) {
      pinyin += match.pinyin + " ";
    }
  }

  return pinyin.trim();
}

function getMeaning(text: string): string {
  const allNames = [...MALE_NAMES, ...FEMALE_NAMES, ...NEUTRAL_NAMES];
  const meanings: string[] = [];

  for (const char of text) {
    const match = allNames.find((n) => n.char === char);
    if (match) {
      meanings.push(`${match.char}(${match.meaning})`);
    }
  }

  return meanings.join(" ");
}

function calculateFiveElements(birthDate: string): any {
  const date = new Date(birthDate);
  const year = date.getFullYear();
  const month = date.getMonth() + 1;
  const day = date.getDate();

  const yearStem = (year - 4) % 10;
  const yearBranch = (year - 4) % 12;

  const stems = ["甲", "乙", "丙", "丁", "戊", "己", "庚", "辛", "壬", "癸"];
  const branches = [
    "子",
    "丑",
    "寅",
    "卯",
    "辰",
    "巳",
    "午",
    "未",
    "申",
    "酉",
    "戌",
    "亥",
  ];

  const stemElements = ["木", "木", "火", "火", "土", "土", "金", "金", "水", "水"];
  const branchElements = [
    "水",
    "土",
    "木",
    "木",
    "土",
    "火",
    "火",
    "土",
    "金",
    "金",
    "土",
    "水",
  ];

  const yearElement = stemElements[yearStem];
  const yearBranchElement = branchElements[yearBranch];

  const monthElement = branchElements[(month - 1) % 12];

  const dayElementIndex = (year + month + day) % 5;
  const dayElement = FIVE_ELEMENTS[dayElementIndex];

  const elementCounts: Record<string, number> = {
    金: 0,
    木: 0,
    水: 0,
    火: 0,
    土: 0,
  };

  elementCounts[yearElement]++;
  elementCounts[yearBranchElement]++;
  elementCounts[monthElement]++;
  elementCounts[dayElement]++;

  const missingElements = FIVE_ELEMENTS.filter(
    (e) => elementCounts[e] === 0
  );
  const dominantElement = Object.entries(elementCounts).reduce((a, b) =>
    a[1] > b[1] ? a : b
  )[0];

  const balance = elementCounts;

  const recommendations = generateElementRecommendations(
    missingElements
  );

  return {
    year: `${stems[yearStem]}${branches[yearBranch]} (${yearElement})`,
    month: `${month} (${monthElement})`,
    day: `${day} (${dayElement})`,
    balance,
    missing_elements: missingElements,
    dominant_element: dominantElement,
    recommendations,
  };
}

function generateElementRecommendations(
  missingElements: string[]
): string[] {
  const recommendations: string[] = [];

  const elementChars: Record<string, any[]> = {
    金: [
      { char: "金", pinyin: "jīn", meaning: "金子, 坚强" },
      { char: "鑫", pinyin: "xīn", meaning: "多金, 富裕" },
      { char: "锐", pinyin: "ruì", meaning: "锐利, 敏锐" },
      { char: "铭", pinyin: "míng", meaning: "铭记, 永志" },
      { char: "锦", pinyin: "jǐn", meaning: "锦缎, 华美" },
    ],
    木: [
      { char: "林", pinyin: "lín", meaning: "森林, 茂盛" },
      { char: "森", pinyin: "sēn", meaning: "森林, 繁茂" },
      { char: "柏", pinyin: "bǎi", meaning: "柏树, 坚毅" },
      { char: "栋", pinyin: "dòng", meaning: "栋梁, 优秀" },
      { char: "桐", pinyin: "tóng", meaning: "梧桐, 高洁" },
    ],
    水: [
      { char: "水", pinyin: "shuǐ", meaning: "水, 智慧" },
      { char: "沐", pinyin: "mù", meaning: "沐浴, 恩泽" },
      { char: "泽", pinyin: "zé", meaning: "恩泽, 润泽" },
      { char: "浩", pinyin: "hào", meaning: "浩大, 广阔" },
      { char: "涵", pinyin: "hán", meaning: "涵养, 包容" },
    ],
    火: [
      { char: "火", pinyin: "huǒ", meaning: "火, 热情" },
      { char: "炎", pinyin: "yán", meaning: "炎热, 兴盛" },
      { char: "灿", pinyin: "càn", meaning: "灿烂, 光辉" },
      { char: "烨", pinyin: "yè", meaning: "光辉, 灿烂" },
      { char: "暖", pinyin: "nuǎn", meaning: "温暖, 关怀" },
    ],
    土: [
      { char: "土", pinyin: "tǔ", meaning: "土地, 稳重" },
      { char: "坤", pinyin: "kūn", meaning: "坤地, 厚德" },
      { char: "坚", pinyin: "jiān", meaning: "坚强, 坚定" },
      { char: "圣", pinyin: "shèng", meaning: "圣贤, 尊贵" },
      { char: "墨", pinyin: "mò", meaning: "墨水, 文雅" },
    ],
  };

  if (missingElements.length > 0) {
    recommendations.push(
      `缺失的五行元素: ${missingElements.join(", ")}, 建议在名字中补充这些元素以保持五行平衡`
    );

    for (const element of missingElements) {
      const chars = elementChars[element] || [];
      const charExamples = chars.slice(0, 3).map((c) => c.char).join(", ");
      recommendations.push(
        `${element}元素推荐字: ${charExamples} 等`
      );
    }
  } else {
    recommendations.push("五行元素比较均衡, 可以根据喜好选择名字");
  }

  return recommendations;
}

async function main() {
  const transport = new StdioServerTransport();
  await server.connect(transport);
  console.error("Chinese Name Generator MCP server running on stdio");
}

main().catch((error) => {
  console.error("Fatal error in main():", error);
  process.exit(1);
});
