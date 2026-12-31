# AGENTS

<skills_system priority="1">

## Available Skills

<!-- SKILLS_TABLE_START -->
<usage>
When users ask you to perform tasks, check if any of the available skills below can help complete the task more effectively. Skills provide specialized capabilities and domain knowledge.

How to use skills:
- Invoke: Bash("openskills read <skill-name>")
- The skill content will load with detailed instructions on how to complete the task
- Base directory provided in output for resolving bundled resources (references/, scripts/, assets/)

Usage notes:
- Only use skills listed in <available_skills> below
- Do not invoke a skill that is already loaded in your context
- Each skill invocation is stateless
</usage>

<available_skills>

<skill>
<name>mc-custom-project-analyzer</name>
<description>"Understand and navigate the mc-customJava project structure, modules, and development guidelines. Use when Claude needs to understand project architecture, locate specific functionality, add new features following project conventions, create new files following directory organization patterns, or work with project-specific modules like mc-custom-core, mc-custom-host-mp, mc-custom-host-api, mc-custom-contract, etc."</description>
<location>project</location>
</skill>

<skill>
<name>skill-creator</name>
<description>Guide for creating effective skills. This skill should be used when users want to create a new skill (or update an existing skill) that extends Claude's capabilities with specialized knowledge, workflows, or tool integrations.</description>
<location>project</location>
</skill>

<skill>
<name>skills-sync-manager</name>
<description>用于同步skills到rules文件的统一管理工具。当需要将skills系统中的技能同步到.joycode/rules/AGENTS.md文件中时使用，支持自动扫描、格式化和更新规则文件。</description>
<location>project</location>
</skill>

<skill>
<name>hj-energy-mp-admin</name>
<description>荟聚绿能MP后台管理接口集成Skill。支持荟聚(HuiJu)商场的绿能(碳中和/环保)功能后台管理，包括分类管理、基础配置、任务配置、任务进度、兑换订单、绿能明细、碳明细、绿能账户等功能模块。支持通过配置环境域名和Cookie鉴权来实现接口调用。</description>
<location>project</location>
</skill>

<skill>
<name>hj-lease-mp-admin</name>
<description>荟聚物品租借MP后台管理接口集成Skill。支持荟聚(HuiJu)商场的物品租借功能后台管理，包括物品配置管理（查询物品列表、获取详情、修改状态、更新物品）和订单管理（查询订单、操作遗失、操作归还、导出订单、查看日志）。支持通过配置环境域名和Cookie鉴权来实现接口调用。</description>
<location>project</location>
</skill>

</available_skills>
<!-- SKILLS_TABLE_END -->

</skills_system>
