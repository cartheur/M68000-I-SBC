#include "aeon.h"
#include <stdio.h>
#include <string.h>

int main(void)
{
    struct aeon_session user = {0};
    char line[130], reply[256];
    puts("Rhodo ready. Type /quit to exit.");
    while (fgets(line, sizeof line, stdin)) {
        if (!strchr(line, '\n') && !feof(stdin)) {
            int c;
            while ((c = getchar()) != '\n' && c != EOF) {}
            puts("Input too long.");
            continue;
        }
        line[strcspn(line, "\r\n")] = 0;
        if (!strcmp(line, "/quit") || !strcmp(line, "aeon quit"))
            break;
        if (!*line)
            continue;
        if (aeon_turn(&user, line, reply))
            printf("Rhodo> %s\n", reply);
        else
            puts("Enter up to 127 printable ASCII characters. Names can use up to 47.");
    }
    return ferror(stdin) ? 1 : 0;
}
