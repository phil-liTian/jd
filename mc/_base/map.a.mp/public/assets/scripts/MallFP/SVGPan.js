/**
 *  SVGPan library 1.2.4 , Version Edited by iascchen@gmail.com, 20130430
 * ======================
 *
 * 1.2.3 fix the issue by changing line 115 in version 1.2.2. To:  setCTM(r, t.getCTM() || t.getScreenCTM());
 *
 * Given an unique existing element with id "viewport" (or when missing, the
 * first g-element), including the the library into any SVG adds the following
 * capabilities:
 *
 *  - Mouse panning
 *  - Mouse zooming (using the wheel)
 *  - Object dragging
 *
 * You can configure the behaviour of the pan/zoom/drag with the variables
 * listed in the CONFIGURATION section of this file.
 *
 * Known issues:
 *
 *  - Zooming (while panning) on Safari has still some issues
 *
 * Releases:
 *
 * 1.2.2, Tue Aug 30 17:21:56 CEST 2011, Andrea Leofreddi
 *    - Fixed viewBox on root tag (#7)
 *    - Improved zoom speed (#2)
 *
 * 1.2.1, Mon Jul  4 00:33:18 CEST 2011, Andrea Leofreddi
 *    - Fixed a regression with mouse wheel (now working on Firefox 5)
 *    - Working with viewBox attribute (#4)
 *    - Added "use strict;" and fixed resulting warnings (#5)
 *    - Added configuration variables, dragging is disabled by default (#3)
 *
 * 1.2, Sat Mar 20 08:42:50 GMT 2010, Zeng Xiaohui
 *    Fixed a bug with browser mouse handler interaction
 *
 * 1.1, Wed Feb  3 17:39:33 GMT 2010, Zeng Xiaohui
 *    Updated the zoom code to support the mouse wheel on Safari/Chrome
 *
 * 1.0, Andrea Leofreddi
 *    First release
 *
 * This code is licensed under the following BSD license:
 *
 * Copyright 2009-2010 Andrea Leofreddi <a.leofreddi@itcharm.com>. All rights reserved.
 *
 * Redistribution and use in source and binary forms, with or without modification, are
 * permitted provided that the following conditions are met:
 *
 *    1. Redistributions of source code must retain the above copyright notice, this list of
 *       conditions and the following disclaimer.
 *
 *    2. Redistributions in binary form must reproduce the above copyright notice, this list
 *       of conditions and the following disclaimer in the documentation and/or other materials
 *       provided with the distribution.
 *
 * THIS SOFTWARE IS PROVIDED BY Andrea Leofreddi ``AS IS'' AND ANY EXPRESS OR IMPLIED
 * WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND
 * FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL Andrea Leofreddi OR
 * CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR
 * CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR
 * SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON
 * ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING
 * NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF
 * ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
 *
 * The views and conclusions contained in the software and documentation are those of the
 * authors and should not be interpreted as representing official policies, either expressed
 * or implied, of Andrea Leofreddi.
 */

"use strict";

/// CONFIGURATION 
/// ====>

var enablePan = 1; // 1 or 0: enable or disable panning (default enabled)
var enableZoom = 1; // 1 or 0: enable or disable zooming (default enabled)
var enableDrag = 0; // 1 or 0: enable or disable dragging (default disabled)
var zoomScale = 0.2; // Zoom sensitivity

var canDragAndPan = true;

/// <====
/// END OF CONFIGURATION 

var root = document.documentElement;

var state = 'none', svgRoot = null, stateTarget, stateOrigin, stateTf;

// begin : chenhao , 20130429 . to show text in svg 
var level;
var zoomvalue = 1;
var moveflag = false;
var svg = null;
// end : chenhao , 20130429 . to show text in svg

setupHandlers(root);

/**
 * Register handlers
 */
function setupHandlers(root) {
    setAttributes(root, {
        // begin : chenhao , 20130429 . to show text in svg
        "onload": "handleLoad(evt)",
        // end : chenhao , 20130429 . to show text in svg
        "onmouseup": "handleMouseUp(evt)",
        "onmousedown": "handleMouseDown(evt)",
        "onmousemove": "handleMouseMove(evt)"
        //"onmouseout" : "handleMouseUp(evt)" // Decomment this to stop the pan functionality when dragging out of the SVG element
    });

    if (navigator.userAgent.toLowerCase().indexOf('webkit') >= 0)
        window.addEventListener('mousewheel', handleMouseWheel, { passive: false }); // Chrome/Safari
    else
        window.addEventListener('DOMMouseScroll', handleMouseWheel, { passive: false }); // Others
}

/**
 * Retrieves the root element for SVG manipulation. The element is then cached into the svgRoot global variable.
 */
function getRoot(root) {
    if (svgRoot == null) {
        var r = root.getElementById("viewport") ? root.getElementById("viewport") : root.documentElement;
        var t = r;

        while (t != root) {
            if (t.getAttribute("viewBox")) {
                svg = t;
                // begin : chenhao , 20130429 . to show text in svg
                t.setAttribute("width", "100%");
                t.setAttribute("height", "100%");
                // end : chenhao , 20130429 . to show text in svg

                setCTM(r, t.getCTM() || t.getScreenCTM());  // fixed the 1.2.2 cann't work in firefox
                var viewBox = t.getAttribute("viewBox");

                t.removeAttribute("viewBox");

                var level = getLevel(viewBox, svg);
            }

            t = t.parentNode;
        }

        svgRoot = r;
    }

    return svgRoot;
}

// begin : chenhao , 20130429 . to show text in svg
/*
 * Use viewbox value, caleulate when the whole graph show in screen, 1px means how much point
 */
function getLevel(viewbox, g) {
    if (level == null) {
        var x, y, width, height;
        var view = viewbox.match(/(\+|-)?[\d\.]+/g);

        if (view) {
            /* get width and height from viewbox */
            x = parseFloat(view[0]);
            y = parseFloat(view[1]);
            width = parseFloat(view[2]) - x;
            height = parseFloat(view[3]) - y;

            var widthLevel = width / g.getBoundingClientRect().width;
            var heightLevel = height / g.getBoundingClientRect().height;
            level = Math.max(widthLevel, heightLevel);
            //console.log(level);
        }
        else
            level = 20;
    }
    return level;
}

/*
 * Calculate the min fontsize which should be display 
 */
function calMinFontSize(zoomvalue) {
    //console.log("zoomvalue = " + zoomvalue);
    return level * 8 / zoomvalue;
}

/**
 * Show all markers when mouse wheel.
 */
function showAllMarkers(root) {
    var fontsize = 14;
    var imagesize = 30;
    var imagenodes = root.getElementsByTagName("image");
    var textnodes = root.getElementsByTagName("text");
    var circlenodes = root.getElementsByClassName("doorno");
    var nodes = [].slice.call(imagenodes).concat([].slice.call(circlenodes)).concat([].slice.call(textnodes));
    var visiblenodes = [];
    var length = nodes.length;

    for (var i = 0; i < length; i++) {
        if (nodes[i].tagName == 'text') {
            var g = root.getElementById(nodes[i].getAttribute("mapareaid"));
            if (g == null) {
                continue;
            }

            var width = g.getBoundingClientRect().width;
            var height = g.getBoundingClientRect().height;
            var textWidth = parseInt(nodes[i].getAttribute("length")) * fontsize / 2;

            nodes[i].firstChild.style.display = "none";
            nodes[i].setAttribute("font-size", fontsize * level / zoomvalue);
            nodes[i].setAttribute('text-anchor', 'middle');

            if ((width > textWidth + 40 && height > 12 + 20) && !checkIsCovered(i, visiblenodes, nodes)) {
                nodes[i].style.visibility = "visible";
                visiblenodes.push(nodes[i]);
            }
            else {
                nodes[i].setAttribute("font-size", fontsize * level / zoomvalue);
                nodes[i].firstChild.setAttribute("font-size", 32 * level / zoomvalue);
                nodes[i].setAttribute('text-anchor', 'start');
                nodes[i].firstChild.style.display = "";

                if (!checkIsCovered(i, visiblenodes, nodes)) {
                    nodes[i].style.visibility = "visible";
                    visiblenodes.push(nodes[i]);
                }
                else {
                    nodes[i].style.visibility = "hidden";
                }
            }
        }
        else if (nodes[i].tagName == 'image') {
            var g = root.getElementById(nodes[i].getAttribute("mapareaid"));
            var width = g.getBoundingClientRect().width;
            var height = g.getBoundingClientRect().height;

            nodes[i].setAttribute("width", imagesize * level / zoomvalue);
            nodes[i].setAttribute("height", imagesize * level / zoomvalue);
            nodes[i].setAttribute("x", parseFloat(nodes[i].getAttribute("cx")) - imagesize * level / 2 / zoomvalue);
            nodes[i].setAttribute("y", parseFloat(nodes[i].getAttribute("cy")) - imagesize * level / 2 / zoomvalue);

            if ((width > imagesize + 10 && height > imagesize + 6) && !checkIsCovered(i, visiblenodes, nodes)) {
                nodes[i].style.visibility = "visible";
                visiblenodes.push(nodes[i]);
            }
            else {
                nodes[i].style.visibility = "hidden";
            }
        } else if (nodes[i].tagName == 'circle') {
            nodes[i].setAttribute("r", 6 * level / zoomvalue);
        }
    }

    var allnodes = root.getElementsByTagName("*");
    var length1 = allnodes.length;

    for (var i = 0; i < length1; i++) {
        var strokewidth = allnodes[i].getAttribute('stroke-width');

        if (strokewidth != null && strokewidth != '') {
            allnodes[i].setAttribute('stroke-width', 1 * level / zoomvalue);
        }
    }

}

/**
 * Check node is covered.
 */
function checkIsCovered(textindex, visiblenodes, nodes) {
    var flag = false;
    var length = visiblenodes.length;
    var rect = nodes[textindex].getBoundingClientRect();
    var left = rect.left - 20;
    var top = rect.top + (rect.height > 20 ? 22 : 0) - 15;
    var right = rect.right + 20;
    var bottom = rect.bottom + 15;

    for (var i = 0; i < length; i++) {
        var rect1 = visiblenodes[i].getBoundingClientRect();
        var left1 = rect1.left;
        var top1 = rect1.top;
        var right1 = rect1.right;
        var bottom1 = rect1.bottom;

        //���
        if (left < left1 && right > left1 && !(top > bottom1 || bottom < top1)) {
            flag = true;
            break;
        }

        //�ұ�
        if (left < right1 && right > right1 && !(top > bottom1 || bottom < top1)) {
            flag = true;
            break;
        }

        //�ϱ�
        if (top < top1 && bottom > top1 && !(right < left1 || left > right1)) {
            flag = true;
            break;
        }

        //�±�
        if (top < bottom1 && bottom > bottom1 && !(right < left1 || left > right1)) {
            flag = true;
            break;
        }

        //�ڲ�����
        if (left > left1 && right < right1 && !(top > bottom1 || bottom < top1)) {
            flag = true;
            break;
        }

        //�ڲ�����
        if (top > top1 && bottom < bottom1 && !(right < left1 || left > right1)) {
            flag = true;
            break;
        }
    }

    return flag;
}

/**
 * Get SVG Point.
 */
function getSVGPoint(x, y) {
    var p = root.createSVGPoint();
    p.x = x;
    p.y = y;

    var g = getRoot(root);
    var p1 = p.matrixTransform(g.getCTM().inverse());

    return p1;
}


function handleLoad(evt) {
    var svgDoc = evt.target.ownerDocument;
    var g = getRoot(svgDoc);    // This function must be called to get the level value
    //showAllMarkers(g);
}
// end : chenhao , 20130429 . to show text in svg

/**
 * Instance an SVGPoint object with given event coordinates.
 */
function getEventPoint(evt) {
    var p = root.createSVGPoint();

    p.x = evt.clientX;
    p.y = evt.clientY;

    return p;
}

/**
 * Sets the current transform matrix of an element.
 */
function setCTM(element, matrix) {
    var s = "matrix(" + matrix.a + "," + matrix.b + "," + matrix.c + "," + matrix.d + "," + matrix.e + "," + matrix.f + ")";

    element.setAttribute("transform", s);
}

/**
 * Dumps a matrix to a string (useful for debug).
 */
function dumpMatrix(matrix) {
    var s = "[ " + matrix.a + ", " + matrix.c + ", " + matrix.e + "\n  " + matrix.b + ", " + matrix.d + ", " + matrix.f + "\n  0, 0, 1 ]";

    return s;
}

/**
 * Sets attributes of an element.
 */
function setAttributes(element, attributes) {
    for (var i in attributes)
        element.setAttributeNS(null, i, attributes[i]);
}

/**
 * Handle mouse wheel event.
 */
function handleMouseWheel(evt) {
    if (!canDragAndPan) return;

    if (!enableZoom)
        return;

    if (evt.preventDefault)
        evt.preventDefault();

    evt.returnValue = false;

    var svgDoc = evt.target.ownerDocument;

    var delta;

    if (evt.wheelDelta)
        delta = evt.wheelDelta / 360; // Chrome/Safari
    else
        delta = evt.detail / -9; // Mozilla

    var z = Math.pow(1 + zoomScale, delta);

    var g = getRoot(svgDoc);

    var p = getEventPoint(evt);

    p = p.matrixTransform(g.getCTM().inverse());

    // Compute new scale matrix in current mouse position
    var k = root.createSVGMatrix().translate(p.x, p.y).scale(z).translate(-p.x, -p.y);

    setCTM(g, g.getCTM().multiply(k));

    if (typeof (stateTf) == "undefined")
        stateTf = g.getCTM().inverse();

    stateTf = stateTf.multiply(k.inverse());

    // begin : chenhao , 20130429 . to show text in svg
    zoomvalue = zoomvalue * z;

    showAllMarkers(svgDoc);
    //clearTimeout(mousewheeltimer);

    //mousewheeltimer = setTimeout(function () {
    //    showAllMarkers(svgDoc);
    //}, 1);

    // end : chenhao , 20130429 . to show text in svg
}

/**
 * Handle mouse move event.
 */
function handleMouseMove(evt) {
    if (evt.preventDefault)
        evt.preventDefault();

    evt.returnValue = false;

    var svgDoc = evt.target.ownerDocument;

    var g = getRoot(svgDoc);

    if (state == 'pan' && enablePan) {
        // Pan mode
        var p = getEventPoint(evt).matrixTransform(stateTf);

        setCTM(g, stateTf.inverse().translate(p.x - stateOrigin.x, p.y - stateOrigin.y));
    } else if (state == 'drag' && enableDrag) {
        // Drag mode
        var p = getEventPoint(evt).matrixTransform(g.getCTM().inverse());

        setCTM(stateTarget, root.createSVGMatrix().translate(p.x - stateOrigin.x, p.y - stateOrigin.y).multiply(g.getCTM().inverse()).multiply(stateTarget.getCTM()));

        stateOrigin = p;
    }

    moveflag = true;
}

/**
 * Handle click event.
 */
function handleMouseDown(evt) {
    if (!canDragAndPan) return;

    if (evt.preventDefault)
        evt.preventDefault();

    evt.returnValue = false;

    var svgDoc = evt.target.ownerDocument;

    var g = getRoot(svgDoc);

    if (
        evt.target.tagName == "svg"
            || !enableDrag // Pan anyway when drag is disabled and the user clicked on an element
        ) {
        // Pan mode
        state = 'pan';

        stateTf = g.getCTM().inverse();

        stateOrigin = getEventPoint(evt).matrixTransform(stateTf);
    } else {
        // Drag mode
        state = 'drag';

        stateTarget = evt.target;

        stateTf = g.getCTM().inverse();

        stateOrigin = getEventPoint(evt).matrixTransform(stateTf);
    }

    moveflag = false;
}

/**
 * Handle mouse button release event.
 */
function handleMouseUp(evt) {
    if (!canDragAndPan) return;

    if (evt.preventDefault)
        evt.preventDefault();

    evt.returnValue = false;

    var svgDoc = evt.target.ownerDocument;

    if (state == 'pan' || state == 'drag') {
        // Quit pan mode
        state = '';
    }
}

/**
 * Scale and panTo.
 */
function scalePanTo(eid)
{
    if(eid == null || root.getElementById(eid) == null)
        return;

    var g = getRoot(root);
    
    var rootRect = root.getBoundingClientRect();
    var eleRect = root.getElementById(eid).getBoundingClientRect();

    var eleCenter = root.createSVGPoint();
    eleCenter.x = eleRect.left + eleRect.width/2
    eleCenter.y = eleRect.top + eleRect.height/2

    var rootCenter = root.createSVGPoint();
    rootCenter.x = rootRect.left + rootRect.width/2
    rootCenter.y = rootRect.top + rootRect.height/2

    var stateTf = g.getCTM().inverse();

    var eleCenter1 = eleCenter.matrixTransform(stateTf);
    var rootCenter1 = rootCenter.matrixTransform(stateTf);

    setCTM(g, stateTf.inverse().translate(rootCenter1.x - eleCenter1.x, rootCenter1.y - eleCenter1.y));

    var z = Math.min(rootRect.height/eleRect.height, rootRect.width/eleRect.width)*0.92;

    // Compute new scale matrix in current mouse position
    var k = root.createSVGMatrix().translate(eleCenter1.x, eleCenter1.y).scale(z).translate(-eleCenter1.x, -eleCenter1.y);

    setCTM(g, g.getCTM().multiply(k));

    stateTf = stateTf.multiply(k.inverse());

    zoomvalue = zoomvalue * z;

    showAllMarkers(root);
}
/* zoom  */
function zoom(name){
    var delta;
    if(name=='zoom'){
        delta = 0.333;
    }else{
        delta = -0.333;
    }
    var z = Math.pow(1 + zoomScale, delta);
    var g = getRoot(root);
    var coord = g.getCTM();
    var x = document.documentElement.offsetWidth/2;
    var y = document.documentElement.offsetHeight/2;
    var p = getEventPoint({clientX:x,clientY:y});
    p = p.matrixTransform(g.getCTM().inverse());

    // Compute new scale matrix in current mouse position
    var k = root.createSVGMatrix().translate(p.x, p.y).scale(z).translate(-p.x, -p.y);

    setCTM(g, g.getCTM().multiply(k));

    zoomvalue = zoomvalue * z;

    showAllMarkers(root);
}
