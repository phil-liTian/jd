<template>
    <div>
        <CustomCode :theme="theme" :language="language" :code="formattedCode">
        </CustomCode>
    </div>
</template>

<script>
import CustomCode from "@/components/code";
import prettier from "prettier/standalone";
import parserHtml from "prettier/parser-html";
// import parserBabel from "prettier/parser-html";
import parserAngular from "prettier/parser-angular";
import parserBabylon from "prettier/parser-babylon";
import parserFlow from "prettier/parser-flow";
import parserGlimmer from "prettier/parser-glimmer";
import parserGraphql from "prettier/parser-graphql";
import parserPostcss from "prettier/parser-postcss";
import parserYaml from "prettier/parser-yaml";
import parserMarkdown from "prettier/parser-markdown";
import parserTypescript from "prettier/parser-typescript";

export default {
    props: {
        code: {
            type: String,
            require: true
        },
        theme: {
            type: String,
            default: () => {
                return ""
                //coy
                //dark
                //funky
                //okaidia
                //solarizedlight
                //tomorrow
                //twilight
            }
        }
    },
    computed: {
        language() {
            return this.detectLanguage(this.code)
        },
        formattedCode(){
            return this.formatCode(this.code)
        }
    },
    components: {
        CustomCode
    },
    name: "CodeHighlighter",
    data() {
        return {

        };
    },
    mounted() {
    },
    methods: {
        detectLanguage(code) {
            if (code.trim().startsWith("<")) {
                return "html";
            } else if (code.trim().startsWith("{") || code.trim().startsWith("[")) {
                return "json";
            } else if (
                code.trim().startsWith("const") ||
                code.trim().startsWith("let") ||
                code.trim().startsWith("function")
            ) {
                return "javascript";
            } else if (code.trim().startsWith("---")) {
                return "yaml";
            } else if (code.trim().startsWith("#")) {
                return "markdown";
            } else {
                return "javascript"; // 默认使用 JavaScript
            }
        },
        getParser(language) {
            switch (language) {
                case "javascript":
                case "js":
                    return "babel";
                case "typescript":
                case "ts":
                    return "typescript";
                case "html":
                    return "html";
                case "css":
                    return "css";
                case "json":
                    return "json";
                case "yaml":
                    return "yaml";
                case "markdown":
                    return "markdown";
                default:
                    return null;
            }
        },
        formatCode(code) {
            let language = this.detectLanguage(code);
            let parser = this.getParser(language);
            if (parser) {
                let formattedCode;
                try {
                    formattedCode = prettier.format(code, {
                        parser: parser,
                        plugins: [
                            // parserBabel,
                            parserHtml,
                            parserPostcss,
                            parserYaml,
                            parserMarkdown,
                            parserTypescript,
                            parserAngular,
                            parserBabylon,
                            parserFlow,
                            parserGlimmer,
                            parserGraphql,
                        ]
                    });
                } catch (e) {
                    formattedCode = code;
                }
                return formattedCode;
            }
            return code;
        }
    }
};
</script>

<style scoped>
/* pre {
    background: #f5f5f5;
    padding: 10px;
    border-radius: 5px;
    overflow-x: auto;
} */
</style>