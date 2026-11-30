# Arrays & Linked Lists

Study notes for the **Arrays & Linked Lists** session (C++). Prepared by Hamdy.

📑 **Slides:** [Open the presentation](https://canva.link/84p8vafdb24373z)

🎬 **Session Recording:** [Watch on Google Drive](https://drive.google.com/drive/folders/1vJ7C_h3K4frnkOn7C605zcLmtnm2lfQy?usp=sharing)

## Contents

- [Part 1: Introduction to Data Structures](#part-1-introduction-to-data-structures)
- [Part 2: Big O Notation](#part-2-big-o-notation)
- [Part 3: Arrays](#part-3-arrays)
- [Part 4: Linked Lists](#part-4-linked-lists)
- [Part 5: Arrays vs. Linked Lists](#part-5-arrays-vs-linked-lists)

---

## Part 1: Introduction to Data Structures

*Organizing data so we can use it fast.*

### What is a Data Structure?

**Definition:** A way of organizing, storing, and managing data in memory so it can be accessed and modified efficiently.

Two key ideas:

- **Organization:** how data is arranged in memory.
- **Operations:** add, remove, search.

**Example:** A library. Books piled on the floor take forever to search. Books sorted on shelves by genre and author are found fast.

### Why Data Structures?

Finding one student ID among **1,000,000**:

| Approach | Cost |
|---|---|
| Random list | up to 1,000,000 checks |
| Right structure (hash table) | about 1 step |

Real-life examples:

| Feature | Data structure |
|---|---|
| Undo button | Stack |
| Browser Back button | Stack of pages |
| GPS navigation | Graph (shortest path) |
| Music next / previous | Doubly Linked List |

### Think of It Like This

| Structure | Analogy |
|---|---|
| Array | Numbered lockers |
| Linked List | A treasure hunt, each clue points to the next |
| Stack | A stack of plates |
| Queue | A coffee shop line |
| Tree | A company org chart |
| Graph | Cities connected by roads |

### Linear vs. Non-Linear

```mermaid
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    DS["Data Structures"] --> L["Linear<br/>(sequential order)"]
    DS --> NL["Non-Linear<br/>(hierarchical / networked)"]
    L --> A["Array (this session)"]
    L --> LL["Linked List (this session)"]
    L --> S["Stack"]
    L --> Q["Queue"]
    NL --> T["Tree"]
    NL --> G["Graph"]

    classDef bw fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef focus fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    class DS,L,NL,S,Q,T,G bw
    class A,LL focus
```

This session focuses on **Arrays** and **Linked Lists**.

---

## Part 2: Big O Notation

*How do we measure efficiency?*

### Measuring growth, not milliseconds

**Definition:** Big O describes how the number of steps grows as the input size `n` grows. Keep the dominant term and ignore constants.

**Example:** `3n + 5` → **O(n)** and `n² + n` → **O(n²)**

The question Big O answers: *"If I double the data, how does the time change?"*

### From Fastest to Slowest

| Complexity | Example | Steps for n = 1,000 |
|---|---|---|
| O(1) Constant | Array access by index | 1 |
| O(log n) | Binary search | about 10 |
| O(n) | Scan a list | 1,000 |
| O(n log n) | Merge sort | about 10,000 |
| O(n²) | Nested loops | 1,000,000 |
| O(2ⁿ) | Brute-force recursion | astronomically large |

### Best, Average and Worst Case

When searching a list for an item:

- **Best:** the item is first → O(1)
- **Average / Worst:** the item is in the middle or last → O(n)

We focus on the **worst case** because it is a performance guarantee.

---

## Part 3: Arrays

### What is an Array?

**Definition:** A collection of elements of the same type, stored in **contiguous memory**, accessed by an integer index.

**Example:** A row of numbered mailboxes. You know the number, so you go straight to it with no searching.

### Address = Base + (i × Size)

- The OS reserves one continuous block of memory.
- With base address 1000 and 4-byte ints, index 3 is at 1000 + (3 × 4) = **1012**.
- One formula, no scanning → access is **O(1)**.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    l1["Address"] a["1000"] b["1004"] c["1008"] d["1012"] e["1016"]
    arr["Arr"] v1["10"] v2["25"] v3["37"] v4["42"] v5["58"]
    l2["Index"] i1["0"] i2["1"] i3["2"] i4["3"] i5["4"]

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class v1,v2,v3,v5 cell
    class v4 active
    class l1,l2,arr,a,b,c,d,e,i1,i2,i3,i4,i5 plain
```

### Declaring and Indexing

Valid indices are `0` to `n − 1`.

```cpp
// Declaration
int scores[5] = {};                        // 5 ints, all 0
int grades[] = { 85, 90, 78, 92, 88 };

// Access (zero-based)
int n = sizeof(grades) / sizeof(grades[0]); // 5
int first = grades[0];                      // 85
int last = grades[n - 1];                   // 88

// grades[5] -> undefined behavior! (no bounds check)
```

### 2D Arrays

- A table of rows and columns.
- Use cases: game boards (chess), pixel grids (images), seating charts (cinema).
- Access with `grid[row][col]`.

A 3×4 grid:

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 5
    corner[" "] c0["Col 0"] c1["Col 1"] c2["Col 2"] c3["Col 3"]
    row0["Row 0"] r00["1"] r01["2"] r02["3"] r03["4"]
    row1["Row 1"] r10["5"] r11["6"] r12["7 (grid[1][2])"] r13["8"]
    row2["Row 2"] r20["9"] r21["10"] r22["11"] r23["12"]

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class r00,r01,r02,r03,r10,r11,r13,r20,r21,r22,r23 cell
    class r12 active
    class corner,c0,c1,c2,c3,row0,row1,row2 plain
```

### 3D Arrays

3D (and higher) arrays exist, for example voxels and CT scans, but they are rare. Think of a Rubik's cube: layers, rows and columns.

### Static vs. Dynamic

- **Static:** fixed size, exact memory fit, no resize overhead.
- **Dynamic** (`std::vector<T>`): grows automatically, may waste capacity.

| Feature | Static | Dynamic |
|---|---|---|
| Size | Fixed | Grows |
| Access | O(1) | O(1) |
| Add | Manual | O(1) amortized, O(n) on resize |

### How `vector<T>` Grows (×2)

When the vector is full, it allocates a new array of double the size, copies everything, and discards the old one.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 9
    old["Old (cap 4)"] a["A"] b["B"] c["C"] d["D"] space:4
    step["push_back('E'):"]:3 msg["allocate cap 8, copy A..D, free old"]:6
    new["New (cap 8)"] i["A"] j["B"] k["C"] l["D"] m["E (new)"] n["free"] o["free"] p["free"]

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class a,b,c,d,i,j,k,l cell
    class m active
    class n,o,p empty
    class old,new,step,msg plain
```

Resizes are rare, so adding stays **O(1) amortized**.

### Insert at the Beginning

**O(n):** every element moves one step to the right.

```cpp
void insertAtBeginning(int value)
{
    if (count >= capacity)
        throw std::runtime_error("Array is full.");

    for (int i = count; i > 0; i--)
        data[i] = data[i - 1];  // shift right, from the END

    data[0] = value;
    count++;
}
```

> ### 🤔 Think About It
> We have `[10, 25, 37, 42, _]` and want to insert `5` at index `0`.
> If we shift from the **left**, what happens to the values?
>
> <details>
> <summary>Show the answer</summary>
>
> Shifting from the left overwrites elements before they are copied, so data is lost.
>
> </details>

### Array Operations at a Glance

| Operation | Complexity |
|---|---|
| Access / update by index | O(1) |
| Insert / delete at the end | O(1) |
| Insert / delete at the beginning | O(n) (shifting) |
| Insert / delete at index `i` | O(n) average |
| Linear search | O(n) |
| Traversal | O(n) |

### `std::array`: Key Functions

Fixed size, O(1) access. Headers: `<array>`, `<algorithm>`

```cpp
std::array<int, 5> a = {42, 10, 58, 25, 37}; // fixed size

a[0];                    // access, no check       O(1)
a.at(1);                 // access, throws if bad  O(1)
a.front();  a.back();    // first / last           O(1)
a.size();                // always 5               O(1)
a.fill(0);               // set every element      O(n)

// <algorithm>
std::sort(a.begin(), a.end());        // O(n log n)
std::reverse(a.begin(), a.end());     // O(n)
std::find(a.begin(), a.end(), 25);    // O(n)

// No push_back / insert / erase: size never changes
```

### `std::vector`: Key Functions

`push_back` is O(1) amortized. Headers: `<vector>`, `<algorithm>`

```cpp
std::vector<int> v = {10, 20, 30};

v.push_back(40);         // add at end       O(1) amort.
v.pop_back();            // remove last      O(1)
v.insert(v.begin(), 5);  // insert at pos    O(n)
v.erase(v.begin() + 1);  // delete at pos    O(n)

v[0];  v.at(1);          // at() checks      O(1)
v.front();  v.back();    // first / last     O(1)
v.size();  v.empty();    // count / empty?   O(1)
v.capacity();            // allocated slots  O(1)
v.reserve(100);          // pre-allocate     O(n)
v.resize(5);             // change size      O(n)
v.clear();               // remove all       O(n)

std::sort(v.begin(), v.end());        // O(n log n)
std::find(v.begin(), v.end(), 20);    // O(n)
```

---

## Part 4: Linked Lists

### What is a Linked List?

**Definition:** Each element lives in a **node** that holds its data and a pointer to the next node. The last node points to `nullptr`.

**Example:** A treasure hunt. Each clue tells you where the next one is.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 9
    H["Head"] space:8
    space:9
    A["10 | next"] space B["25 | next"] space C["37 | next"] space D["42 | next"] space N["NULL"]
    H --> A
    A --> B
    B --> C
    C --> D
    D --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C,D node
    class H,N plain
```

### Node, Head, Tail

- **Node** = data + next.
- **Head** = the first node, your **only entry point**.
- **Tail** = the last node, gives O(1) insert at the end.
- Nodes can be anywhere in memory.

### The Node Class

`next` is the pointer that links the chain.

```cpp
class Node
{
public:
    int data;       // the value
    Node* next;     // nullptr if last node

    Node(int value)
    {
        data = value;
        next = nullptr;
    }
};
```

### The LinkedList Class

`head`, `tail` and `count` describe the whole list.

```cpp
class LinkedList
{
private:
    Node* head;
    Node* tail;
    int count;
public:
    LinkedList() : head(nullptr), tail(nullptr), count(0) {}
    ~LinkedList();                    // free all nodes

    void insertAtBeginning(int value);
    void insertAtEnd(int value);
    void deleteFromBeginning();
    void deleteFromEnd();
    int  search(int value) const;     // index or -1
    void print() const;
    int  size() const { return count; }
};
```

### Key Insight: `next`

- **Array:** the connection is *implicit* (address arithmetic).
- **Linked List:** the connection is *explicit* (stored in `next`).

### Four Types

| Type | Pointers | Use cases |
|---|---|---|
| Singly | 1 pointer, forward only | Stacks, queues, undo |
| Doubly | `next` + `prev`, both directions | Browser history, music player |
| Circular Singly | Tail points to head | Round-robin scheduling |
| Circular Doubly | Both of the above | OS process scheduling, wrap-around playlist |

### Linked List Operations at a Glance

| Operation | Complexity |
|---|---|
| Insert / delete at the beginning | O(1) |
| Insert at the end | O(1) with a tail pointer, O(n) without |
| Delete from the end | O(n) in singly (SLL), O(1) in doubly (DLL) |
| Insert / delete at a position | O(n) to find it |
| Access by index and search | O(n) |

### Insert at the Beginning (SLL)

**O(1):** no traversal, no shifting. Compare this with inserting at the beginning of an array.

```cpp
void LinkedList::insertAtBeginning(int value)
{
    Node* newNode = new Node(value);
    if (head == nullptr) { head = tail = newNode; }
    else
    {
        newNode->next = head;  // 1. point to old head
        head = newNode;        // 2. move head to new node
    }
    count++;
}
```

Step by step, `insertAtBeginning(5)`:

**1. Create `newNode(5)`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 9
    NLABEL["newNode"] space H["Head"] space:6
    space:9
    X["5 | NULL"] space A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    NLABEL --> X
    H --> A
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C node
    class X active
    class NLABEL,H,N plain
```

**2. Link `newNode->next = head`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 9
    NLABEL["newNode"] space H["Head"] space:6
    space:9
    X["5 | next"] space A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    NLABEL --> X
    H --> A
    X --> A
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C node
    class X active
    class NLABEL,H,N plain
```

**3. Move `head = newNode`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 9
    H["Head"] space:8
    space:9
    X["5 | next"] space A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    H --> X
    X --> A
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C node
    class X active
    class H,N plain
```

### Insert at the End (SLL)

**O(1)** thanks to the tail pointer.

```cpp
void LinkedList::insertAtEnd(int value)
{
    Node* newNode = new Node(value);
    if (head == nullptr) { head = tail = newNode; }
    else
    {
        tail->next = newNode;  // 1. link after old tail
        tail = newNode;        // 2. move tail to new node
    }
    count++;
}
```

Step by step, `insertAtEnd(40)`:

**1. Create `newNode(40)`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    H["Head"] space:3 T["Tail"] space:2
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    space:7
    space:4 X["40 | NULL"] space:2
    space:7
    space:4 NLABEL["newNode"] space:2
    H --> A
    T --> C
    NLABEL --> X
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C node
    class X active
    class H,T,NLABEL,N plain
```

**2. Link `tail->next = newNode`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 9
    H["Head"] space:3 T["Tail"] space NLABEL["newNode"] space:2
    space:9
    A["10 | next"] space B["20 | next"] space C["30 | next"] space X["40 | next"] space N["NULL"]
    H --> A
    T --> C
    NLABEL --> X
    A --> B
    B --> C
    C --> X
    X --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C node
    class X active
    class H,T,NLABEL,N plain
```

**3. Move `tail = newNode`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 9
    H["Head"] space:5 T["Tail"] space:2
    space:9
    A["10 | next"] space B["20 | next"] space C["30 | next"] space X["40 | next"] space N["NULL"]
    H --> A
    T --> X
    A --> B
    B --> C
    C --> X
    X --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C node
    class X active
    class H,T,N plain
```

### Delete from the Beginning

**O(1).** Reset the tail if the list becomes empty.

```cpp
void LinkedList::deleteFromBeginning()
{
    if (head == nullptr) return;   // empty list

    Node* temp = head;             // 1. remember old head
    head = head->next;             // 2. move head forward
    delete temp;                   // 3. free the memory
    count--;

    if (head == nullptr) tail = nullptr;
}
```

Step by step, `deleteFromBeginning()`:

**1. Save `temp = head`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    T["temp"] space:6
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    space:7
    H["Head"] space:6
    T --> A
    H --> A
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class B,C node
    class A active
    class T,H,N plain
```

**2. Move `head = head->next`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    T["temp"] space H["Head"] space:4
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    T --> A
    H --> B
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class B,C node
    class A active
    class T,H,N plain
```

**3. `delete temp`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 5
    H["Head"] space T["Tail"] space:2
    space:5
    B["20 | next"] space C["30 | next"] space N["NULL"]
    H --> B
    T --> C
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class B,C node
    class H,T,N plain
```

### Delete from the End

**O(n).** We must find the node before the tail.

```cpp
void LinkedList::deleteFromEnd()
{
    if (head == nullptr) return;
    if (head == tail) { deleteFromBeginning(); return; }

    Node* curr = head;
    while (curr->next != tail)     // node before the tail
        curr = curr->next;

    delete tail;
    tail = curr;
    tail->next = nullptr;
    count--;
}
```

Step by step, `deleteFromEnd()`:

**1. Start `curr = head`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    CUR["curr"] space:3 T["Tail"] space:2
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    space:7
    H["Head"] space:6
    CUR --> A
    H --> A
    T --> C
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C node
    class CUR,H,T,N plain
```

**2. Walk until `curr->next == tail`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    H["Head"] space CUR["curr"] space T["Tail"] space:2
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    H --> A
    CUR --> B
    T --> C
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B node
    class C active
    class H,CUR,T,N plain
```

**3. `delete tail`, move `tail = curr`, set `tail->next = nullptr`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 5
    H["Head"] space T["Tail"] space:2
    space:5
    A["10 | next"] space B["20 | next"] space N["NULL"]
    H --> A
    T --> B
    A --> B
    B --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B node
    class H,T,N plain
```

### Search, Print & Destructor

All **O(n)**: each one walks the list. Header: `<iostream>`

```cpp
int LinkedList::search(int value) const
{
    int index = 0;
    for (Node* p = head; p != nullptr; p = p->next, index++)
        if (p->data == value) return index;
    return -1;
}

void LinkedList::print() const
{
    for (Node* p = head; p != nullptr; p = p->next)
        std::cout << p->data << " -> ";
    std::cout << "nullptr\n";
}

LinkedList::~LinkedList()
{
    while (head != nullptr) deleteFromBeginning();
}
```

Step by step, `search(30)`:

**1. Check index 0 (`10 != 30`):**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    P["p"] space:6
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    P --> A
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class B,C node
    class A active
    class P,N plain
```

**2. Move `p = p->next`, check index 1 (`20 != 30`):**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    space:2 P["p"] space:4
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    P --> B
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,C node
    class B active
    class P,N plain
```

**3. Move `p = p->next`, check index 2 (`30 == 30` → return `2`):**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    space:4 P["p"] space:2
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space R["Found (2)"]
    P --> C
    A --> B
    B --> C
    C --> R

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B node
    class C active
    class P,R plain
```

`print()` walks from `Head` to `nullptr`:

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    H["Head"] space:6
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space N["nullptr"]
    H --> A
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C node
    class H,N plain
```

Step by step, the destructor `~LinkedList()`:

**1. Initial list:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 7
    H["Head"] space:6
    space:7
    A["10 | next"] space B["20 | next"] space C["30 | next"] space N["NULL"]
    H --> A
    A --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class A,B,C node
    class H,N plain
```

**2. After 1st `deleteFromBeginning()`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 5
    H["Head"] space:4
    space:5
    B["20 | next"] space C["30 | next"] space N["NULL"]
    H --> B
    B --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class B,C node
    class H,N plain
```

**3. After 2nd `deleteFromBeginning()`:**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 3
    H["Head"] space:2
    space:3
    C["30 | next"] space N["NULL"]
    H --> C
    C --> N

    classDef node fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class C node
    class H,N plain
```

**4. After 3rd `deleteFromBeginning()` (empty):**

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 1
    H["Head"]
    space
    N["NULL"]
    space
    T["Tail"]
    H --> N
    T --> N

    classDef plain fill:none,stroke:none,color:#4a86c8
    class H,T,N plain
```

### `std::list`: Key Functions

Doubly linked, no random access. Headers: `<list>`, `<algorithm>`

```cpp
std::list<int> l = {20, 30};          // doubly linked

l.push_front(10);   l.push_back(40);   // O(1)
l.front();          l.back();          // O(1)
l.pop_front();      l.pop_back();      // O(1)
l.size();           l.empty();         // O(1)

auto it = std::find(l.begin(), l.end(), 30);  // O(n)
l.insert(it, 25);        // insert before it    O(1)
l.erase(it);             // delete at it        O(1)

l.remove(25);            // delete all 25s      O(n)
l.reverse();             // reverse order       O(n)
l.sort();                // member sort         O(n log n)
l.unique();              // drop adjacent dups  O(n)

// No l[i]: there is no random access
```

### `std::forward_list`: Key Functions

Singly linked, no `size()` or `push_back()`. Headers: `<forward_list>`, `<iterator>`

```cpp
std::forward_list<int> f = {20, 30};  // singly linked

f.push_front(10);        // add at front        O(1)
f.pop_front();           // remove first        O(1)
f.front();  f.empty();   // first / empty?      O(1)

f.insert_after(f.begin(), 25);   // O(1)
f.erase_after(f.begin());        // O(1)

f.remove(30);            // delete all 30s      O(n)
f.reverse();             // reverse order       O(n)
f.sort();                // member sort         O(n log n)

auto n = std::distance(f.begin(), f.end());   // O(n)

// No size(), push_back() or back()
```

---

## Part 5: Arrays vs. Linked Lists

*There is no universal winner.*

### Head-to-Head

| Operation | Array | SLL | DLL |
|---|---|---|---|
| Access by index | O(1) | O(n) | O(n) |
| Insert at beginning | O(n) | O(1) | O(1) |
| Insert at end | O(1) | O(1)\* | O(1)\* |
| Delete at beginning | O(n) | O(1) | O(1) |
| Delete at end | O(1) | O(n) | O(1) |

\* With a tail pointer.

- Access by index → **Array** wins.
- Insert / delete at the beginning → **Linked List** wins.
- Insert at the end → equal (with a tail pointer).
- Search and traversal → equal.
- Delete at the end → **Array** or **DLL**.

### Why Theory Isn't Everything

- **Arrays:** neighbors load together in one cache line (64 bytes).
- **Linked lists:** every pointer jump can be a cache miss.

Both are O(n) to traverse, but on large data an array traversal can be around 10× faster in practice.

### Linked List O(1): Only If You Already Hold the Node

Insert / delete is O(1) **only for the pointer update**. Finding the position first still costs O(n).

**Example:** Delete the 500th of 1,000 items. By index, a linked list needs 499 hops (O(n)). With a node reference in a DLL, it is O(1).

### Pick the Right Tool

| Prefer Arrays | Prefer Linked Lists |
|---|---|
| Frequent random access | Frequent front insert / delete |
| Stable or known size | Size changes a lot |
| Cache performance matters | You hold node references |
| Tight memory (no pointers) | Building stacks and queues |

### Practical Example: Task Queue

Add at the back, remove from the front. Both are O(1) here. With an array, front removal is O(n). Headers: `<list>`, `<string>`

```cpp
class TaskQueue
{
private:
    std::list<std::string> tasks;

public:
    void addTask(const std::string& name)
    {
        tasks.push_back(name);   // O(1) at the back
    }

    void processNext()
    {
        if (tasks.empty()) return;
        tasks.pop_front();       // O(1) at the front
    }
};
```

### Golden Rules

1. Arrays: O(1) access. Linked Lists: O(1) front insert / delete.
2. Linked List O(1) is only the pointer step. Finding the spot may cost O(n).
3. Never lose your **Head**.
4. Keep a **Tail** for fast end insertion.
5. Big O shows the shape of growth, not exact runtime.
6. No data structure is universally better.

### Decision Framework

| Question | Answer |
|---|---|
| Frequent random access? | Yes → Array |
| Frequent front insert / delete? | Yes → Linked List |
| Know the size in advance? | Yes → Static array<br>No → `vector<T>` / Linked List |
| Need both directions? | Yes → Doubly Linked List<br>No → Singly Linked List |

---

**Looking ahead:** Stacks, Queues, Trees and Sorting. All of them build on pointer thinking and complexity analysis.
