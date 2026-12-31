#!/bin/bash

# Chinese Name Generator MCP Server - Quick Test Script

echo "=================================="
echo "Chinese Name Generator MCP Server"
echo "=================================="
echo ""

# Check if dist directory exists
if [ ! -d "dist" ]; then
    echo "Building the project..."
    npm run build
    echo ""
fi

echo "Starting MCP Inspector..."
echo "This will open a web browser for interactive testing"
echo ""

npx @modelcontextprotocol/inspector node dist/index.js
