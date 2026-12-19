#include "aeon.h"

/* Keep the conversation core independent of stdio and the host runtime. */
static char *append(char *out, const char *text)
{
    while (*text)
        *out++ = *text++;
    *out = 0;
    return out;
}

static int starts(const char *text, const char *prefix)
{
    while (*prefix)
        if (*text++ != *prefix++)
            return 0;
    return 1;
}

static int same(const char *a, const char *b)
{
    return starts(a, b) && starts(b, a);
}

int aeon_turn(struct aeon_session *s, const char *input, char reply[256])
{
    char key[128], raw[128];
    unsigned n = 0, pos = 0;
    for (; input[pos]; ++pos) {
        unsigned char c = input[pos];
        if (pos >= 127 || c < 32 || c > 126)
            return 0;
        if (c == ' ' && (!n || raw[n-1] == ' '))
            continue;
        raw[n] = c;
        key[n++] = c >= 'A' && c <= 'Z' ? c + 32 : c;
    }
    if (n && raw[n-1] == ' ')
        --n;
    raw[n] = 0;
    while (n && (key[n-1] == '?' || key[n-1] == '.' || key[n-1] == '!' || key[n-1] == ' '))
        --n;
    if (!n)
        return 0;
    key[n] = 0;

    /* Each reply contains at most one substitution of up to 127 bytes. */
    unsigned prefix = starts(key, "my name is ") ? 11 : starts(key, "call me ") ? 8 : 0;
    if (prefix) {
        if (n - prefix >= sizeof s->name)
            return 0;
        for (unsigned i = prefix; i < n; ++i)
            s->name[i-prefix] = raw[i];
        s->name[n-prefix] = 0;
        append(append(append(reply, "OK I will call you "), s->name), ".");
    } else if (same(key, "what is my name") || same(key, "my name")) {
        if (*s->name)
            append(append(append(reply, "You said your name is "), s->name), "?");
        else
            append(reply, "I don't know. What is your name?");
    } else if (same(key, "what did i just say") || same(key, "what did i say")) {
        if (*s->previous)
            append(append(append(reply, "You said \""), s->previous), "\".");
        else
            append(reply, "This is our first turn.");
    } else if (same(key, "what is your name") || same(key, "who are you"))
        append(reply, "I am called Rhodo.");
    else if (same(key, "hello") || same(key, "hi"))
        append(reply, "Hi there!");
    else
        append(reply, "Could you rephrase that?");
    append(s->previous, raw);
    return 1;
}
