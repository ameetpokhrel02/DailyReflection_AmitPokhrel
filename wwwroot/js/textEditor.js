// JavaScript functions for text selection and manipulation in Blazor
window.textEditorHelper = {
    // Get selected text and cursor position
    getSelection: function(elementId) {
        const element = document.getElementById(elementId);
        if (!element) return null;
        
        return {
            text: element.value.substring(element.selectionStart, element.selectionEnd),
            start: element.selectionStart,
            end: element.selectionEnd,
            fullText: element.value
        };
    },
    
    // Replace selected text or insert at cursor
    replaceSelection: function(elementId, replacement) {
        const element = document.getElementById(elementId);
        if (!element) return false;
        
        const start = element.selectionStart;
        const end = element.selectionEnd;
        const text = element.value;
        
        // Replace selected text or insert at cursor
        const before = text.substring(0, start);
        const after = text.substring(end);
        element.value = before + replacement + after;
        
        // Set cursor position after inserted text
        const newPos = start + replacement.length;
        element.selectionStart = newPos;
        element.selectionEnd = newPos;
        
        // Trigger input event so Blazor knows value changed
        element.dispatchEvent(new Event('input', { bubbles: true }));
        
        return element.value;
    },
    
    // Wrap selected text with prefix and suffix (for bold, italic, etc.)
    wrapSelection: function(elementId, prefix, suffix, placeholder) {
        const element = document.getElementById(elementId);
        if (!element) return false;
        
        const start = element.selectionStart;
        const end = element.selectionEnd;
        const text = element.value;
        const selected = text.substring(start, end);
        
        let replacement;
        if (selected.length > 0) {
            // Wrap selected text
            replacement = prefix + selected + suffix;
        } else {
            // No selection, insert placeholder
            replacement = prefix + placeholder + suffix;
        }
        
        const before = text.substring(0, start);
        const after = text.substring(end);
        element.value = before + replacement + after;
        
        // Select the wrapped text (or placeholder)
        const newStart = start + prefix.length;
        const newEnd = newStart + (selected.length > 0 ? selected.length : placeholder.length);
        element.selectionStart = newStart;
        element.selectionEnd = newEnd;
        element.focus();
        
        // Trigger input event
        element.dispatchEvent(new Event('input', { bubbles: true }));
        
        return element.value;
    },
    
    // Insert text at beginning of line (for headings, lists)
    insertAtLineStart: function(elementId, prefix, placeholder) {
        const element = document.getElementById(elementId);
        if (!element) return false;
        
        const start = element.selectionStart;
        const text = element.value;
        
        // Find start of current line
        let lineStart = text.lastIndexOf('\n', start - 1) + 1;
        
        // Check if prefix already exists at line start
        const lineText = text.substring(lineStart, start);
        if (lineText.trim().startsWith(prefix.trim())) {
            // Already has prefix, don't add again
            return element.value;
        }
        
        // Insert prefix at line start
        const before = text.substring(0, lineStart);
        const after = text.substring(lineStart);
        
        if (after.trim().length === 0) {
            // Empty line, add prefix + placeholder
            element.value = before + prefix + placeholder;
            const newPos = before.length + prefix.length + placeholder.length;
            element.selectionStart = before.length + prefix.length;
            element.selectionEnd = newPos;
        } else {
            // Existing line, add prefix before it
            element.value = before + prefix + after;
            const newPos = lineStart + prefix.length + (start - lineStart);
            element.selectionStart = newPos;
            element.selectionEnd = newPos;
        }
        
        element.focus();
        element.dispatchEvent(new Event('input', { bubbles: true }));
        
        return element.value;
    },
    
    // Focus the text area
    focus: function(elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.focus();
        }
    }
};
