/**
 * @license Copyright (c) 2003-2020, CKSource - Frederico Knabben. All rights reserved.
 * For licensing, see LICENSE.md or https://ckeditor.com/legal/ckeditor-oss-license
 */

// The editor creator to use.
import ClassicEditorBase from "@ckeditor/ckeditor5-editor-classic/src/classiceditor";

import GeneralHtmlSupport from "../mp-html-support/src/generalhtmlsupport";

import Essentials from "@ckeditor/ckeditor5-essentials/src/essentials";

import Heading from "@ckeditor/ckeditor5-heading/src/heading";

import Bold from "@ckeditor/ckeditor5-basic-styles/src/bold";
import Italic from "@ckeditor/ckeditor5-basic-styles/src/italic";
import Underline from "@ckeditor/ckeditor5-basic-styles/src/underline";
import Strikethrough from "@ckeditor/ckeditor5-basic-styles/src/strikethrough";

import Fontbackgroundcolor from "@ckeditor/ckeditor5-font/src/fontbackgroundcolor";
import Fontcolor from "@ckeditor/ckeditor5-font/src/fontcolor";
import Fontfamily from "@ckeditor/ckeditor5-font/src/fontfamily";
import Fontsize from "@ckeditor/ckeditor5-font/src/fontsize";

import Link from "@ckeditor/ckeditor5-link/src/link";

import Indent from "@ckeditor/ckeditor5-indent/src/indent";
import List from "@ckeditor/ckeditor5-list/src/list";

import Alignment from "@ckeditor/ckeditor5-alignment/src/alignment";
import ListProperties from "@ckeditor/ckeditor5-list/src/listproperties";

import Image from "@ckeditor/ckeditor5-image/src/image";
import ImageCaption from "@ckeditor/ckeditor5-image/src/imagecaption";
import ImageStyle from "@ckeditor/ckeditor5-image/src/imagestyle";
import ImageResize from "@ckeditor/ckeditor5-image/src/imageresize";
import ImageToolbar from "@ckeditor/ckeditor5-image/src/imagetoolbar";
import ImageUpload from "@ckeditor/ckeditor5-image/src/imageupload";

import Table from "@ckeditor/ckeditor5-table/src/table";
import TableToolbar from "@ckeditor/ckeditor5-table/src/tabletoolbar";

import SourceEditing from "@ckeditor/ckeditor5-source-editing/src/sourceediting";

import MediaEmbed from "@ckeditor/ckeditor5-media-embed/src/mediaembed";
import Paragraph from "@ckeditor/ckeditor5-paragraph/src/paragraph";

//import TextTransformation from '@ckeditor/ckeditor5-typing/src/texttransformation'

import Autoformat from "@ckeditor/ckeditor5-autoformat/src/autoformat";
import BlockQuote from "@ckeditor/ckeditor5-block-quote/src/blockquote";

//import Language from '@ckeditor/ckeditor5-language/src/textpartlanguage'
//import PasteFromOffice from '@ckeditor/ckeditor5-paste-from-office/src/pastefromoffice'
//import UploadAdapter from '@ckeditor/ckeditor5-adapter-ckfinder/src/uploadadapter'
//import CKFinder from '@ckeditor/ckeditor5-ckfinder/src/ckfinder'
//import EasyImage from '@ckeditor/ckeditor5-easy-image/src/easyimage'
//import ImageInsert from '@ckeditor/ckeditor5-image/src/imageinsert'

export default class ClassicEditor extends ClassicEditorBase {}

// Plugins to include in the build.
ClassicEditor.builtinPlugins = [
  GeneralHtmlSupport,

  Essentials,
  Heading,

  Bold,
  Italic,
  Underline,
  Strikethrough,

  Fontbackgroundcolor,
  Fontcolor,
  Fontfamily,
  Fontsize,

  Link,

  Indent,
  List,
  ListProperties,

  Alignment,
  Autoformat,
  BlockQuote,

  Image,
  ImageCaption,
  ImageStyle,
  ImageResize,
  ImageToolbar,
  ImageUpload,

  Table,
  TableToolbar,

  SourceEditing,

  MediaEmbed,
  Paragraph
];

// Editor configuration.
ClassicEditor.defaultConfig = {
  htmlSupport: {
    allow: [
      {
        name: /.*/,
        attributes: true,
        classes: true,
        styles: true
      }
    ]
  },
  toolbar: {
    items: [
      "heading",
      "|",
      "bold",
      "italic",
      "underline",
      "strikethrough",

      "fontFamily",
      "fontsize",
      "fontColor",
      "fontBackgroundColor",
      "link",

      "|",
      "indent",
      "outdent",
      "bulletedList",
      "numberedList",
      "alignment",

      "uploadImage",
      "insertTable",

      "sourceEditing",
      "undo",
      "redo",

      "mediaEmbed",

      "code",
      "subscript",
      "superscript",

      "specialCharacters"
    ]
  },
  image: {
    toolbar: [
      "imageStyle:inline",
      "imageStyle:block",
      "imageStyle:side",
      "|",
      "toggleImageCaption",
      "imageTextAlternative",
      "imageStyle:full",
      "imageStyle:side",
      "|",
      "imageTextAlternative"
    ]
  },
  list: {
    properties: {
      styles: true,
      startIndex: true,
      reversed: true
    }
  },
  table: {
    contentToolbar: ["tableColumn", "tableRow", "mergeTableCells"]
  },
  // This value must be kept in sync with the language defined in webpack.config.js.
  language: "en"
};
