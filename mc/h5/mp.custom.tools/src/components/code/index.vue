<template>
    <pre style="white-space: pre-wrap;font-size: 14px;"><code  v-html="html"></code></pre>
</template>
<script>
import Prism from 'prismjs';

export default {
    props: {
        code: {
            type: String,
            require: true
        },
        language: {
            type: String,
            default: () => {
                return "json"
            }
        },
        theme: {
            type: String
        }
    },
    async mounted() {
        if (this.theme) {
            require(`prismjs/themes/prism-${this.theme}.css`);
        } else {
            require('prismjs/themes/prism.css');
        }
        this.initCode(this.code);
    },
    data() {
        return {
            html: ""
        }
    },
    watch: {
        code(nval, oval) {
            this.initCode(nval);
        }
    },
    methods: {
        initCode(code) {
            try {
                require(`prismjs/components/prism-${this.language}`);
            } catch {
                require(`prismjs/components/prism-textile`);
            }
            this.html = Prism.highlight(code, Prism.languages[this.language], this.language)
        }
    }
}
</script>