//*****************************************************************************
//** 1758. Minimum Changes To Make Alternating Binary String        leetcode **
//*****************************************************************************
//** Bits march along in a patterned line,
//** We test each step against zero and one’s design.
//** Count the flips where rhythm goes awry,
//** Choose the smaller path to set it the right way.
//*****************************************************************************

int minOperations(char* s) {
    int coffee = 0;
    int len = strlen(s);
    for(int i = 0; i < len; i++) coffee += s[i] != "01"[i & 1];
    return (coffee < (len - coffee)) ? coffee : (len - coffee);   
}