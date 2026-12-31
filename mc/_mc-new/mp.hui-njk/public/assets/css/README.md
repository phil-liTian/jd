/*
 * Layout CSS Files Organization
 * 
 * This directory contains CSS files organized by scope and purpose:
 * 
 * Structure:
 * ├── global.css       - Global styles, variables, resets, utilities
 * ├── layout.css      - Layout-specific styles (sidebar, header, footer)
 * ├── components/     - Reusable UI components
 * ├── pages/          - Page-specific styles
 * └── themes/         - Theme-specific styles
 *
 * Usage:
 * 
 * In layout.njk:
 * {% block css %}
 * <link href="/assets/css/global.css" rel="stylesheet" />
 * <link href="/assets/css/layout.css" rel="stylesheet" />
 * {% endblock %}
 *
 * In page templates:
 * {% extends "layout.njk" %}
 * {% block css %}
 * <link href="/assets/css/pages/home.css" rel="stylesheet" />
 * {% endblock %}
 */
