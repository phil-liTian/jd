#!/usr/bin/env node

const { 
  Document, 
  Packer, 
  Paragraph, 
  TextRun, 
  HeadingLevel, 
  AlignmentType,
  Table,
  TableRow,
  TableCell,
  WidthType,
  BorderStyle,
  ShadingType,
  VerticalAlign,
  LevelFormat,
  PageBreak,
  Numbering
} = require('docx');
const fs = require('fs');
const path = require('path');

// 创建编号配置
const createNumbering = () => ({
  config: [
    {
      reference: "bullet-list",
      levels: [{
        level: 0,
        format: LevelFormat.BULLET,
        text: "•",
        alignment: AlignmentType.LEFT,
        style: {
          paragraph: {
            indent: { left: 720, hanging: 360 }
          }
        }
      }]
    },
    {
      reference: "numbered-list",
      levels: [{
        level: 0,
        format: LevelFormat.DECIMAL,
        text: "%1.",
        alignment: AlignmentType.LEFT,
        style: {
          paragraph: {
            indent: { left: 720, hanging: 360 }
          }
        }
      }]
    }
  ]
});

// 创建表格边框样式
const tableBorder = { style: BorderStyle.SINGLE, size: 1, color: "CCCCCC" };
const cellBorders = { top: tableBorder, bottom: tableBorder, left: tableBorder, right: tableBorder };

// 创建个人信息表格
const createPersonalInfoTable = (name, department, position) => new Table({
  columnWidths: [3000, 6360], // 总宽度9360 DXA (Letter页面1英寸边距)
  rows: [
    new TableRow({
      children: [
        new TableCell({
          borders: cellBorders,
          width: { size: 3000, type: WidthType.DXA },
          children: [new Paragraph({ children: [new TextRun({ text: "姓名", bold: true })] })]
        }),
        new TableCell({
          borders: cellBorders,
          width: { size: 6360, type: WidthType.DXA },
          children: [new Paragraph({ children: [new TextRun(name)] })]
        })
      ]
    }),
    new TableRow({
      children: [
        new TableCell({
          borders: cellBorders,
          width: { size: 3000, type: WidthType.DXA },
          children: [new Paragraph({ children: [new TextRun({ text: "部门", bold: true })] })]
        }),
        new TableCell({
          borders: cellBorders,
          width: { size: 6360, type: WidthType.DXA },
          children: [new Paragraph({ children: [new TextRun(department)] })]
        })
      ]
    }),
    new TableRow({
      children: [
        new TableCell({
          borders: cellBorders,
          width: { size: 3000, type: WidthType.DXA },
          children: [new Paragraph({ children: [new TextRun({ text: "岗位", bold: true })] })]
        }),
        new TableCell({
          borders: cellBorders,
          width: { size: 6360, type: WidthType.DXA },
          children: [new Paragraph({ children: [new TextRun(position)] })]
        })
      ]
    }),
    new TableRow({
      children: [
        new TableCell({
          borders: cellBorders,
          width: { size: 3000, type: WidthType.DXA },
          children: [new Paragraph({ children: [new TextRun({ text: "报告日期", bold: true })] })]
        }),
        new TableCell({
          borders: cellBorders,
          width: { size: 6360, type: WidthType.DXA },
          children: [new Paragraph({ children: [new TextRun("2025年12月")] })]
        })
      ]
    })
  ]
});

// 创建主要业绩成果部分
const createAchievementsSection = () => [
  new Paragraph({
    heading: HeadingLevel.HEADING_1,
    children: [new TextRun("一、主要业绩成果")]
  }),
  new Paragraph({
    heading: HeadingLevel.HEADING_2,
    children: [new TextRun("1.1 项目交付与贡献")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("核心项目交付：主导完成5个重要项目，累计代码量约15万行")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("电商平台重构项目：带领5人团队完成全站技术栈升级，从Vue2迁移至Vue3 + TypeScript")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("移动端H5项目：开发高性能移动端应用，支持100万+日活用户")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("后台管理系统：设计并实现可配置化表单引擎，提升运营效率80%")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("关键功能实现：独立完成微前端架构设计、性能监控平台、可视化报表系统等核心功能模块，覆盖500万+用户")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("项目质量：代码评审通过率98%，缺陷率控制在0.3%以内，获得团队\"质量之星\"称号")]
  }),
  new Paragraph({
    heading: HeadingLevel.HEADING_2,
    children: [new TextRun("1.2 技术能力提升")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("技术创新：引入Vite构建工具，项目构建速度提升300%，开发效率提升40%")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("性能优化：通过代码分割、懒加载、缓存策略等优化手段，页面加载速度提升60%，首屏渲染时间减少至0.8秒")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("架构优化：重构组件库，组件复用率提升75%，减少重复开发工时约500小时，节省开发成本约30万元")]
  }),
  new Paragraph({
    heading: HeadingLevel.HEADING_2,
    children: [new TextRun("1.3 团队协作贡献")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("知识分享：组织12次技术分享，覆盖React Hooks原理、性能优化、微前端架构等8个技术主题")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("代码规范：制定并推广前端代码规范，团队代码质量提升50%，代码审查效率提升30%")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("新人培养：指导3名新人，平均上手周期缩短15天，其中1人获得\"最佳新人\"称号")]
  })
];

// 创建不足与改进部分
const createImprovementsSection = () => [
  new Paragraph({
    heading: HeadingLevel.HEADING_1,
    children: [new TextRun("二、不足与待改进点")]
  }),
  new Paragraph({
    heading: HeadingLevel.HEADING_2,
    children: [new TextRun("2.1 技术深度待加强")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("现状：在Node.js服务端渲染(SSR)和性能调优方面掌握不够深入，遇到复杂性能问题时解决效率较低")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("改进计划：2026年将系统学习SSR技术原理和性能调优方法论，每月完成2个实战项目，争取在Q2成为团队SSR技术专家")]
  }),
  new Paragraph({
    heading: HeadingLevel.HEADING_2,
    children: [new TextRun("2.2 架构设计经验不足")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("现状：大型项目架构设计经验欠缺，前期规划不够完善，导致后期重构成本较高")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("改进计划：参与3个大型项目架构设计，向资深架构师学习最佳实践，阅读5本架构设计经典书籍，在Q3完成架构设计能力提升")]
  })
];

// 创建明年计划部分
const createPlansSection = () => [
  new Paragraph({
    heading: HeadingLevel.HEADING_1,
    children: [new TextRun("三、2026年计划与建议")]
  }),
  new Paragraph({
    heading: HeadingLevel.HEADING_2,
    children: [new TextRun("3.1 个人发展目标")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("技术精进：深入掌握微前端架构和性能优化领域，成为团队该领域的技术专家")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("架构能力：主导2个大型项目的架构设计，提升系统设计能力，争取晋升为架构师")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("影响力：在团队内建立技术影响力，成为前端性能优化方向的技术布道者，输出5篇高质量技术文章")]
  }),
  new Paragraph({
    heading: HeadingLevel.HEADING_2,
    children: [new TextRun("3.2 对团队工作的建议")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("技术栈升级：建议团队逐步迁移到Vite + Vue3 + TypeScript技术栈，预计可提升开发效率50%")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("流程优化：推行自动化测试流程，预计可节省测试时间30%，提升产品质量")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("工具建设：开发组件文档自动生成工具，解决团队文档维护困难问题，提升整体效率40%")]
  })
];

// 创建AI实践部分
const createAISection = () => [
  new Paragraph({
    heading: HeadingLevel.HEADING_1,
    children: [new TextRun("四、AI实践与思考")]
  }),
  new Paragraph({
    heading: HeadingLevel.HEADING_2,
    children: [new TextRun("4.1 AI技术应用实践")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("代码生成：使用GitHub Copilot生成40%的基础代码，节省开发时间约200小时")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("代码审查：利用AI进行代码质量检查，发现并修复150个潜在问题，缺陷率降低25%")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("文档生成：通过AI辅助生成技术文档，效率提升60%，文档完整度提升80%")]
  }),
  new Paragraph({
    heading: HeadingLevel.HEADING_2,
    children: [new TextRun("4.2 AI辅助工作思考")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("效率提升：AI在重复性编码工作中表现优异，使我能将更多精力投入到架构设计和复杂问题解决")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("质量保障：AI代码审查作为人工审查的补充，有效降低了代码缺陷率，提升了代码质量")]
  }),
  new Paragraph({
    numbering: { reference: "bullet-list", level: 0 },
    children: [new TextRun("未来展望：计划探索AI在自动化测试、性能优化建议、代码重构等领域的应用，预计可进一步提升团队效率30%")]
  })
];

// 创建总结部分
const createConclusionSection = () => [
  new Paragraph({
    heading: HeadingLevel.HEADING_1,
    children: [new TextRun("五、总结与展望")]
  }),
  new Paragraph({
    children: [new TextRun("2025年是充实而富有挑战的一年，在技术能力、项目经验和团队协作方面都取得了显著进步。面对2026年，我将继续保持学习热情，不断提升专业能力，为团队创造更大价值。同时，我也将积极探索AI技术在软件开发中的应用，推动团队向智能化开发转型。")]
  }),
  new Paragraph({}),
  new Paragraph({
    children: [new TextRun("报告人：张明")]
  }),
  new Paragraph({
    children: [new TextRun("日期：2025年12月")]
  })
];

// 生成文档
async function generateYearEndSummary() {
  try {
    // 创建文档
    const doc = new Document({
      numbering: createNumbering(),
      styles: {
        default: {
          document: {
            run: {
              font: "Arial",
              size: 24
            }
          }
        },
        paragraphStyles: [
          {
            id: "Title",
            name: "Title",
            basedOn: "Normal",
            run: {
              size: 36,
              bold: true,
              color: "000000",
              font: "Arial"
            },
            paragraph: {
              spacing: { before: 240, after: 240 },
              alignment: AlignmentType.CENTER
            }
          },
          {
            id: "Heading1",
            name: "Heading 1",
            basedOn: "Normal",
            next: "Normal",
            quickFormat: true,
            run: {
              size: 28,
              bold: true,
              color: "000000",
              font: "Arial"
            },
            paragraph: {
              spacing: { before: 240, after: 120 },
              outlineLevel: 0
            }
          },
          {
            id: "Heading2",
            name: "Heading 2",
            basedOn: "Normal",
            next: "Normal",
            quickFormat: true,
            run: {
              size: 26,
              bold: true,
              color: "000000",
              font: "Arial"
            },
            paragraph: {
              spacing: { before: 180, after: 120 },
              outlineLevel: 1
            }
          }
        ]
      },
      sections: [
        {
          properties: {
            page: {
              margin: {
                top: 1440,
                right: 1440,
                bottom: 1440,
                left: 1440
              }
            }
          },
          children: [
            // 标题
            new Paragraph({
              heading: HeadingLevel.TITLE,
              children: [new TextRun("2025年度前端工程师工作总结报告")]
            }),
            new Paragraph({}),
            
            // 个人信息
            createPersonalInfoTable("张明", "技术研发部 - 前端组", "高级前端工程师"),
            
            // 主要内容
            ...createAchievementsSection(),
            
            new Paragraph({ children: [new PageBreak()] }),
            
            ...createImprovementsSection(),
            
            ...createPlansSection(),
            
            new Paragraph({ children: [new PageBreak()] }),
            
            ...createAISection(),
            
            ...createConclusionSection()
          ]
        }
      ]
    });

    // 生成Word文档
    const buffer = await Packer.toBuffer(doc);
    const outputPath = path.join(__dirname, '前端工程师年终总结报告-张明.docx');
    fs.writeFileSync(outputPath, buffer);
    
    console.log(`年终总结报告已生成：${outputPath}`);
    return outputPath;
  } catch (error) {
    console.error('生成文档时出错：', error);
    throw error;
  }
}

// 如果直接运行此脚本
if (require.main === module) {
  generateYearEndSummary()
    .then(outputPath => {
      console.log('文档生成成功！');
    })
    .catch(error => {
      console.error('文档生成失败：', error);
      process.exit(1);
    });
}

module.exports = { generateYearEndSummary };