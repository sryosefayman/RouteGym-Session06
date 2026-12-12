(function ($) {
    const original = $.validator.methods.regex;
    $.validator.addMethod('regex', function (value, element, pattern) {
        if (!pattern.includes('\\p{')) return original.call(this, value, element, pattern);
        if (this.optional(element)) return true;
        const match = new RegExp(pattern, 'u').exec(value);
        return match !== null && match.index === 0 && match[0].length === value.length;
    });
})(jQuery);
