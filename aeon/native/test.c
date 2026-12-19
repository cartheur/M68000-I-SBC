#include "aeon.h"
#include <assert.h>
#include <string.h>

int main(void)
{
    struct aeon_session a = {0}, b = {0};
    char reply[256], line[129];
    assert(aeon_turn(&a, "My name is Alex", reply));
    assert(aeon_turn(&a, "What did I just say?", reply));
    assert(!strcmp(reply, "You said \"My name is Alex\"."));
    assert(aeon_turn(&b, "What is my name?", reply));
    assert(!strcmp(reply, "I don't know. What is your name?"));
    memset(line, 'a', 128);
    line[128] = 0;
    assert(!aeon_turn(&a, line, reply));
    line[127] = 0;
    assert(aeon_turn(&a, line, reply));
    assert(!aeon_turn(&a, "Call me 123456789012345678901234567890123456789012345678", reply));
    assert(aeon_turn(&a, "WHAT is   my name?", reply));
    assert(!strcmp(reply, "You said your name is Alex?"));
    assert(aeon_turn(&a, "Call me Sam.", reply));
    assert(aeon_turn(&a, "My name", reply));
    assert(!strcmp(reply, "You said your name is Sam?"));
}
