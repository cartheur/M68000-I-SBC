#ifndef AEON_H
#define AEON_H

struct aeon_session {
    char name[48];
    char previous[128];
};

/* Zero-initialize a session. Input and output must be separate buffers.
   Returns zero for rejected input without changing session state. */
int aeon_turn(struct aeon_session *session, const char *input, char reply[256]);

#endif
