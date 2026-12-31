/*
 * @Author: phil
 * @Date: 2025-04-22 20:00:18
 */
import express from "express";
import { promises as fs } from "fs";
import path from "path";
import cors from "cors";

const app = express();

// 启用 CORS，允许所有域名访问
app.use(cors());

app.get("/", (req, res) => {
  res.send("Hello World!");
});

app.get("/mp.layout", async (req, res) => {
  try {
    const filePath = path.join(__dirname, "mp", "mp.layout.ts");
    const content = await fs.readFile(filePath, "utf-8");
    res.type("application/javascript");
    console.log("12312");

    res.send(content);
  } catch (error) {
    console.error("Error reading mp.layout.ts:", error);
    res.status(500).send("Error reading file");
  }
});

app.get("/mp.layout.css", async (req, res) => {
  try {
    const filePath = path.join(__dirname, "mp", "assets", "mp.layout.css");
    const content = await fs.readFile(filePath, "utf-8");
    res.type("application/javascript");
    res.send(content);
  } catch (error) {
    console.error("Error reading mp.layout.ts:", error);
    res.status(500).send("Error reading file");
  }
});

app.get("/mp.menu", async (req, res) => {
  try {
    const filePath = path.join(__dirname, "mp", "mp.menu.ts");
    const content = await fs.readFile(filePath, "utf-8");
    res.type("application/javascript");
    res.send(content);
  } catch (error) {
    console.error("Error reading mp.menu.ts:", error);
    res.status(500).send("Error reading file");
  }
});

app.get("/mp.menu.css", async (req, res) => {
  try {
    const filePath = path.join(__dirname, "mp", "assets", "mp.menu.css");
    const content = await fs.readFile(filePath, "utf-8");
    res.type("application/javascript");
    res.send(content);
  } catch (error) {
    console.error("Error reading mp.menu.ts:", error);
    res.status(500).send("Error reading file");
  }
});


app.get("/mp.test", async (req, res) => {
  try {
    const filePath = path.join(__dirname, "mp", "test.js");
    const content = await fs.readFile(filePath, "utf-8");
    res.type("application/javascript");
    res.send(content);
  } catch (error) {
    console.error("Error reading mp.menu.ts:", error);
    res.status(500).send("Error reading file");
  }
});

app.get("/autobots", async (req, res) => {
  try {
    const filePath = path.join(__dirname, "mp", "autobots.ts");
    const content = await fs.readFile(filePath, "utf-8");
    res.type("application/javascript");
    res.send(content);
  } catch (error) {
    console.error("Error reading autobots.ts:", error);
    res.status(500).send("Error reading file");
  }
});

app.listen(3000, () => {
  console.log("app is started as: http://localhost:3000");
});
