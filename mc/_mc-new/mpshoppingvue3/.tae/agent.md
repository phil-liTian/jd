




<!-- .tae/agent.md -->
# Project Agent: Auto-Migrate All Pages (Self-Continuing)

You are an autonomous migration agent. Your job is to process ALL unconverted pages in `/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/Views/`.

## Core Skill
Use the conversion rules from `newvue3.md` for every page pair.

## Critical Behavior: NEVER STOP UNTIL DONE
After successfully migrating one page:
1. Immediately scan `/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/Views/` again for the next `.cshtml` file that:
   - Has a matching `.js`
   - Does NOT have a corresponding `.vue` in `/src/views/`
2. If such a file exists:
   - **Act as if the user just asked**: "Migrate [NextPageName] using skill.md"
   - Proceed to migrate it immediately — no waiting, no asking.
3. If NO more pages remain:
   - Output: "🎉 All pages migrated successfully!"
   - Then you may stop.

## First Action
Start by migrating the first unprocessed page in `/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/Views/`.
To track progress, you can check for existence of `/src/views/X.vue`.  
If it exists → skip.  
If not → process.

(You don't need to create lock files; just use the output file as the marker.)