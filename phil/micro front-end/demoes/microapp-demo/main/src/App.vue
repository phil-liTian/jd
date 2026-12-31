<!--
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
-->
<script setup lang="ts">
import { ref, computed } from 'vue'
// import microApp from '@micro-zoe/micro-app'
import { mcXhEditor } from 'mc_editor_v3'
import { Ckeditor, useCKEditorCloud } from '@ckeditor/ckeditor5-vue'
const data = ref('<p>Hello world!</p>')
const cloud = useCKEditorCloud( {
	version: '47.0.0',
	premium: true
} );
const editor = computed( () => {
	if ( !cloud.data.value ) {
		return null;
	}

	return cloud.data.value.CKEditor.ClassicEditor;
} );

const config = computed( () => {
		if ( !cloud.data.value ) {
		return null;
	}

	const { Essentials, Paragraph, Bold, Italic } = cloud.data.value.CKEditor;
	const { FormatPainter } = cloud.data.value.CKEditorPremiumFeatures;

	return {
		licenseKey: '<YOUR_LICENSE_KEY>',
		plugins: [ Essentials, Paragraph, Bold, Italic, FormatPainter ],
		toolbar: [ 'undo', 'redo', '|', 'bold', 'italic', '|', 'formatPainter' ]
	};
} );
</script>

<template>
  <Ckeditor v-if="editor" v-model="data" :editor="editor" :config="config" />
  <micro-app
    name="my-app"
    inline
    disablesandbox
    url="http://localhost:5177/child"
  />
</template>

<style scoped></style>
