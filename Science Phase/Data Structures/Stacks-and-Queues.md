# Stacks & Queues

Study notes for the **Stacks & Queues (Array Implementation)** session (C++). Prepared by Hamdy.

📑 **Slides:** [Open the presentation](https://canva.link/or32yxkfm6xx55z)

🎬 **Session Recording:** [Watch on Google Drive](https://drive.google.com/drive/folders/1hmnt4djFR55ir2n4ZIJc5r8vONDoYhuX?usp=sharing)

## Contents

- [Part 1: Stacks and Queues Basics](#part-1-stacks-and-queues-basics)
- [Part 2: Stack with an Array](#part-2-stack-with-an-array)
- [Part 3: Queue with an Array](#part-3-queue-with-an-array)
- [Part 4: Stacks and Queues in Practice](#part-4-stacks-and-queues-in-practice)
- [Part 5: Array vs. Linked List Versions](#part-5-array-vs-linked-list-versions)

---

## Part 1: Stacks and Queues Basics

*What stacks and queues are, how they differ, and why an array is a good base for building them.*

### What Are Stacks and Queues?

**Definition:** Both are **linear** data structures that restrict where data can enter and leave.

- **Stack:** add and remove at the **same end**.
- **Queue:** add at **one end**, remove at the **other**.

The restriction is the feature: simpler code and O(1) speed.

**Example:** A stack of plates (you take the plate you put last) and a coffee shop line (the first person in line is served first).

### Abstract Data Type (ADT)

**Definition:** An ADT describes *what* the operations do, not *how* the data is stored.

**Example:** Stack and Queue are ADTs. We can build them with an array or a linked list.

```mermaid
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    ADT["ADT: what it does<br/>push, pop, enqueue, dequeue"] --> IMP["Implementation<br/>how it is stored"]
    IMP --> A["Array (this session)"]
    IMP --> LL["Linked List"]

    classDef bw fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef focus fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    class ADT,IMP,LL bw
    class A focus
```

This session builds both structures on top of an **array**.

### Stack vs. Queue at a Glance

| Feature | Stack | Queue |
|---|---|---|
| Rule | **LIFO**: Last In, First Out | **FIFO**: First In, First Out |
| Analogy | A stack of plates | A coffee shop line |
| Add | `push` (on top) | `enqueue` (at the rear) |
| Remove | `pop` (from the top) | `dequeue` (from the front) |
| Look without removing | `peek` / `top` | `peek` / `front` |
| Indexes we track | `top` | `front`, `rear` |

### Real-Life Examples

| Stack | Queue |
|---|---|
| Undo button | Printer jobs |
| Browser Back button | Customer support tickets |
| Function calls (call stack) | Keyboard input buffer |
| Checking balanced brackets | Breadth-first search (BFS) |

### Linear vs. Non-Linear

```mermaid
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    DS["Data Structures"] --> L["Linear<br/>(sequential order)"]
    DS --> NL["Non-Linear<br/>(hierarchical / networked)"]
    L --> A["Array"]
    L --> LL["Linked List"]
    L --> S["Stack (this session)"]
    L --> Q["Queue (this session)"]
    NL --> T["Tree"]
    NL --> G["Graph"]

    classDef bw fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef focus fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    class DS,L,NL,A,LL,T,G bw
    class S,Q focus
```

Stack and Queue are linear structures, like Array and Linked List.

### Why an Array?

| Structure | How it fits an array |
|---|---|
| Stack | Uses only **one end** of the array: insert and delete there are **O(1)**. |
| Queue | Adds at the end (**O(1)**) but deletes at the beginning (**O(n)**). It needs a trick: a **circular array**. |

A stack only touches one end, so an array fits it perfectly. A queue touches both ends, so a naive array makes `dequeue` slow. We fix that in Part 3.

---

## Part 2: Stack with an Array

*Build a LIFO stack on an array with one `top` index: push, pop, peek, and what happens when it is full.*

### What Is a Stack?

**Definition:** A collection where you add (**push**), remove (**pop**) and read (**peek**) at **one end only**: the top.

**Example:** A stack of plates. You add and take from the top. Nobody pulls a plate from the middle.

**Last In, First Out:** the last value in (30) is the first value out.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 3
    space ptxt["push ↓ / pop ↑"] space
    T["top"] n30["30"] s1["last in"]
    space n20["20"] space
    B["bottom"] n10["10"] s2["first in"]
    T --> n30
    B --> n10

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class n20,n10 cell
    class n30 active
    class ptxt,T,B,s1,s2 plain
```

### The Array Behind the Stack

- **Index 0** is the **bottom** of the stack.
- The end of the used part is the **top**.
- `top` stores the **index** of the top element.
- Only the end is used, so **nothing shifts**.

A stack holding 10, 20, 30 in an array of capacity 5:

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    space:3 T["top"] space:2
    arr["Arr"] a["10"] b["20"] c["30"] d["free"] e["free"]
    idx["Index"] i0["0"] i1["1"] i2["2"] i3["3"] i4["4"]
    T --> c

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class a,b cell
    class c active
    class d,e empty
    class T,arr,idx,i0,i1,i2,i3,i4 plain
```

`top = 2`. With capacity 5, valid indices are `0` to `4`.

### Key Insight: `top`

- **Array stack:** `top` is just an `int` index.
- **Linked-list stack:** `top` would be a pointer to the first node.

### Empty and Full

- **Empty:** `top == -1`, so `pop` and `peek` underflow.
- **Full:** `top == capacity - 1`, so `push` would overflow. Our `push` grows the array first (see [When the Array Is Full](#when-the-array-is-full)).

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    l1["Empty"] a1["free"] a2["free"] a3["free"] a4["free"] a5["free"]
    note["top = -1 (no element)"]:6
    space:5 T["top"]
    l2["Full"] b1["10"] b2["20"] b3["30"] b4["40"] b5["50"]
    T --> b5

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class b1,b2,b3,b4 cell
    class b5 active
    class a1,a2,a3,a4,a5 empty
    class l1,l2,note,T plain
```

Full: `top = 4 = capacity - 1`.

### The `ArrayStack` Class

The state: `data` is the array, `capacity` is the maximum size, `top` is the top index (`-1` means empty). The constructor allocates the array with `new`, and the destructor frees it with `delete[]`. Headers: `<iostream>`, `<stdexcept>`. The snippets assume `using namespace std;`.

```cpp
class ArrayStack
{
private:
    int* data;        // the array
    int capacity;     // maximum number of elements
    int top;          // index of top element, -1 if empty
    void grow();      // double the capacity when full

public:
    ArrayStack(int size = 5) : capacity(size), top(-1)
    { data = new int[capacity]; }
    ~ArrayStack() { delete[] data; }   // free the array
    // ... methods below
};
```

The public interface:

```cpp
// inside the public section
void push(int value);
int  pop();
int  peek();
bool isEmpty() { return top == -1; }
bool isFull()  { return top == capacity - 1; }
int  size()    { return top + 1; }
void print();
```

- `isEmpty()`: `top == -1`
- `isFull()`: `top == capacity - 1`
- `size()`: `top + 1`

### Stack Operations at a Glance

| Operation | Meaning | Complexity |
|---|---|---|
| `push(x)` | Add `x` on top | O(1) amortized (O(n) when it grows) |
| `pop()` | Remove and return the top | O(1) |
| `peek()` | Read the top, don't remove | O(1) |
| `isEmpty()` / `isFull()` | Check the state | O(1) |
| `size()` | Number of elements | O(1) |
| `print()` / search | Visit every element | O(n) |

### Push

**O(1) amortized:** check for overflow, move `top` up, store the value. No shifting. (`grow()` is explained in [When the Array Is Full](#when-the-array-is-full).)

```cpp
void ArrayStack::push(int value)
{
    if (isFull())
        grow();                     // full? double the capacity

    top++;                          // 1. move top up
    data[top] = value;              // 2. store the value
}
```

`push(40)`: `top++` moves to the next free slot, then `data[top] = 40`.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    space:3 T1["top"] space:2
    l1["Before"] a1["10"] a2["20"] a3["30"] a4["free"] a5["free"]
    cap["↓ push(40)"]:6
    space:4 T2["top"] space
    l2["After"] b1["10"] b2["20"] b3["30"] b4["40"] b5["free"]
    msg["top: 2 → 3"]:6
    T1 --> a3
    T2 --> b4

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class a1,a2,b1,b2,b3 cell
    class a3,b4 active
    class a4,a5,b5 empty
    class T1,T2,l1,l2,cap,msg plain
```

> ### 🤔 Think About It
> Why does `top` start at `-1` and not at `0`?
>
> <details>
> <summary>Show the answer</summary>
>
> `top = 0` would mean an element exists at index 0. `-1` means none, so the first `top++` lands on `0`.
>
> </details>

### Pop

**O(1):** check for underflow, read `data[top]`, move `top` down, return the value.

```cpp
int ArrayStack::pop()
{
    if (isEmpty())
        throw runtime_error("Stack underflow.");

    int value = data[top];          // 1. read the top value
    top--;                          // 2. move top down
    return value;
}
```

`pop()` returns 40. Only `top` moves: the 40 stays in memory but is ignored.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    space:4 T1["top"] space
    l1["Before"] a1["10"] a2["20"] a3["30"] a4["40"] a5["free"]
    cap["↓ pop()"]:6
    space:3 T2["top"] space:2
    l2["After"] b1["10"] b2["20"] b3["30"] b4["40 (stale)"] b5["free"]
    msg["top: 3 → 2"]:6
    T1 --> a4
    T2 --> b3

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class a1,a2,a3,b1,b2 cell
    class a4,b3 active
    class a5,b4,b5 empty
    class T1,T2,l1,l2,cap,msg plain
```

> ### 🤔 Think About It
> After `pop()`, is the value `40` erased from the array?
>
> <details>
> <summary>Show the answer</summary>
>
> No. Only `top` moves. The slot is treated as free and the next `push` overwrites it (**logical deletion**).
>
> </details>

### Peek and Print

- `peek()`: look at the top, no pop. **O(1)**.
- `print()`: walk from the top down to the bottom. **O(n)**.

```cpp
int ArrayStack::peek()
{
    if (isEmpty())
        throw runtime_error("Stack is empty.");
    return data[top];               // look, don't remove
}

void ArrayStack::print()
{
    for (int i = top; i >= 0; i--)  // top down to bottom
        cout << data[i] << " ";
    cout << "\n";
}
```

### Using the Stack

Push 10, 20, 30. `print()` shows the top first. `peek()` keeps the 30, `pop()` removes it.

```cpp
ArrayStack s(5);

s.push(10);
s.push(20);
s.push(30);

s.print();                          // 30 20 10
cout << s.peek() << "\n";           // 30, still 3
cout << s.pop()  << "\n";           // 30, now 2
cout << s.size() << "\n";           // 2
```

### When the Array Is Full

- **Option 1:** Throw an error. Simple, but the stack has a hard limit.
- **Option 2:** Grow the array ×2 like `vector<T>`: **O(1) amortized**, O(n) on resize.

Our `push` uses Option 2: `if (isFull()) grow();`. `grow()` allocates a 2× array, copies every element, and frees the old one. It is **O(n)**, but it runs rarely.

```cpp
void ArrayStack::grow()
{
    int newCapacity = capacity * 2;
    int* bigger = new int[newCapacity];

    for (int i = 0; i <= top; i++)
        bigger[i] = data[i];        // copy every element

    delete[] data;                  // free the old array
    data = bigger;
    capacity = newCapacity;
}
```

`push(50)` on a full stack:

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 9
    old["Old (cap 4)"] a["10"] b["20"] c["30"] d["40"] space:4
    step["push(50) on a full stack:"]:3 msg["allocate cap 8, copy 10..40, free old"]:6
    new["New (cap 8)"] i["10"] j["20"] k["30"] l["40"] m["50 (new)"] n["free"] o["free"] p["free"]

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class a,b,c,d,i,j,k,l cell
    class m active
    class n,o,p empty
    class old,new,step,msg plain
```

### `std::stack`: Key Functions

`pop()` returns `void`: call `top()` first. Our own `pop()` returns the value. Headers: `<stack>`, `<vector>`

```cpp
stack<int> s;                  // default container: deque

s.push(10);  s.push(20);       // add on top       O(1)
s.top();                       // read the top     O(1)
s.pop();                       // remove (void!)   O(1)
s.size();    s.empty();        // count / empty?   O(1)

// Same stack, backed by an array-based container
stack<int, vector<int>> sv;

// No s[i] and no iteration: only the top is reachable
```

---

## Part 3: Queue with an Array

*Build a FIFO queue on an array: why shifting fails, and how a circular array gives O(1) enqueue and dequeue.*

> ### 🤔 Question of the Session
> A queue adds at one end and removes from the other. How can an array do both in **O(1)**?
>
> <details>
> <summary>Show the answer</summary>
>
> Treat the array as a **ring** and wrap the indices around with `%`. We build up to it in this part.
>
> </details>

### What Is a Queue?

**Definition:** A collection where you add at the **rear** (**enqueue**) and remove from the **front** (**dequeue**).

**Example:** A coffee shop line. New customers join at the back, and the first in line is served first.

**First In, First Out:** values join at the rear and leave from the front.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    space F["front"] space:2 R["rear"] space
    dq["dequeue ←"] a["10"] b["20"] c["30"] d["40"] eq["← enqueue"]
    msg["First in, first out"]:6
    F --> a
    R --> d

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class b,c,d cell
    class a active
    class F,R,dq,eq,msg plain
```

### Front, Rear and Count

- **Front:** index of the first element (next to leave).
- **Rear:** index of the last element (newest).
- **Count:** how many elements are inside.

A queue touches **both ends** of the array, and that causes a problem.

### Queue Operations at a Glance

| Operation | Meaning | Complexity |
|---|---|---|
| `enqueue(x)` | Add `x` at the rear | O(1) amortized (O(n) when it grows) |
| `dequeue()` | Remove and return the front | O(1) with a circular array |
| `peek()` | Read the front, don't remove | O(1) |
| `isEmpty()` / `isFull()` | Check the state | O(1) |
| `size()` | Number of elements | O(1) |
| `print()` / search | Visit every element | O(n) |

### Attempt 1: Shift on Dequeue

Keep `front` at `0` and shift everything left after each `dequeue`. Correct, but **O(n)**: too slow. It has the same shifting cost as inserting at the beginning of an array.

```cpp
int dequeue()
{
    int value = data[0];
    for (int i = 1; i < count; i++)
        data[i - 1] = data[i];      // shift LEFT, every time!
    count--;
    return value;
}
```

With 1,000,000 elements, one `dequeue` moves up to 1,000,000 values.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    l1["Before"] a1["10"] a2["20"] a3["30"] a4["free"] a5["free"]
    cap["↓ dequeue(): return 10, shift left"]:6
    l2["After"] b1["20"] b2["30"] b3["free"] b4["free"] b5["free"]
    msg["O(n) per dequeue"]:6

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class a2,a3,b1,b2 cell
    class a1 active
    class a4,a5,b3,b4,b5 empty
    class l1,l2,cap,msg plain
```

### Attempt 2: Move `front` Forward

Move `front` right instead of shifting: `dequeue` is **O(1)**. But `rear` hits the end, and the queue says full.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    space:3 F["front"] space R["rear"]
    arr["Arr"] a["free"] b["free"] c["30"] d["40"] e["50"]
    idx["Index"] i0["0"] i1["1"] i2["2"] i3["3"] i4["4"]
    F --> c
    R --> e

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class c,d cell
    class e active
    class a,b empty
    class F,R,arr,idx,i0,i1,i2,i3,i4 plain
```

`front = 2`, `rear = 4`. Since `rear == capacity - 1`, the queue says full, but indices 0 and 1 are free.

> ### 🤔 Think About It
> The queue reaches the array end, with 2 free slots at the start. Where does the next `enqueue` go?
>
> <details>
> <summary>Show the answer</summary>
>
> At index `0`. `rear` wraps around to the start of the array: a **circular queue**.
>
> </details>

### The Fix: Circular Queue

Treat the array as a **ring**. Wrap around with:

```cpp
next = (current + 1) % capacity
```

`front` and `rear` both wrap with `% capacity`. Nothing shifts, so `enqueue` and `dequeue` are **O(1)** and free slots are reused.

```mermaid
%%{init: {'theme': 'neutral'}}%%
flowchart LR
    n0["0"] --> n1["1"] --> n2["2"] --> n3["3"] --> n4["4"]
    n4 -. "wrap: (4 + 1) % 5 = 0" .-> n0

    classDef bw fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef focus fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    class n1,n2,n3 bw
    class n0,n4 focus
```

### The `ArrayQueue` Class

The state: `front` is the first element, `rear` is the last, `count` is how many are inside. We start with `rear = -1`. Headers: `<iostream>`, `<stdexcept>`

```cpp
class ArrayQueue
{
private:
    int* data;       // the array
    int capacity;    // maximum number of elements
    int front;       // index of the first element
    int rear;        // index of the last element
    int count;       // number of elements inside
    void grow();     // double the capacity when full
public:
    ArrayQueue(int size = 5)
        : capacity(size), front(0), rear(-1), count(0)
    { data = new int[capacity]; }
    ~ArrayQueue() { delete[] data; }
    // ... methods below
};
```

The public interface:

```cpp
// inside the public section
void enqueue(int value);
int  dequeue();
int  peek();
bool isEmpty() { return count == 0; }
bool isFull()  { return count == capacity; }
int  size()    { return count; }
void print();
```

- `isEmpty()`: `count == 0`
- `isFull()`: `count == capacity`
- `size()`: `count`

### Empty vs. Full

**Count** tells the two apart:

- **Empty:** `count = 0`.
- **Full:** `count = capacity`.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    l1["Empty"] a1["free"] a2["free"] a3["free"] a4["free"] a5["free"]
    note["front = 0, rear = -1, count = 0"]:6
    space:2 R["rear"] F["front"] space:2
    l2["Full"] b1["60"] b2["70"] b3["30"] b4["40"] b5["50"]
    msg["front = 2, rear = 1, count = 5 = capacity"]:6
    R --> b2
    F --> b3

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class b1,b2,b4,b5 cell
    class b3 active
    class a1,a2,a3,a4,a5 empty
    class l1,l2,note,msg,R,F plain
```

> ### 🤔 Think About It
> With only `front` and `rear`, full and empty queues can look the same. How do we tell them apart?
>
> <details>
> <summary>Show the answer</summary>
>
> Keep a `count`: `0` means empty, `capacity` means full. (Or leave one slot unused.)
>
> </details>

### Enqueue

**O(1) amortized:** grow if full, advance `rear` with `%`, store the value, then `count++`.

```cpp
void ArrayQueue::enqueue(int value)
{
    if (isFull())
        grow();                         // full? double the capacity

    rear = (rear + 1) % capacity;       // 1. advance rear
    data[rear] = value;                 // 2. store the value
    count++;                            // 3. one more element
}
```

`enqueue(60)`: `rear = (4 + 1) % 5 = 0` wraps to the start, then the value is stored.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    space:3 F1["front"] space R1["rear"]
    l1["Before"] a1["free"] a2["free"] a3["30"] a4["40"] a5["50"]
    cap["↓ enqueue(60)"]:6
    space R2["rear"] space F2["front"] space:2
    l2["After"] b1["60"] b2["free"] b3["30"] b4["40"] b5["50"]
    msg["rear: 4 → 0, count: 3 → 4"]:6
    F1 --> a3
    R1 --> a5
    R2 --> b1
    F2 --> b3

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class a3,a4,b3,b4,b5 cell
    class a5,b1 active
    class a1,a2,b2 empty
    class l1,l2,cap,msg,F1,R1,F2,R2 plain
```

### Growing a Circular Queue

A circular queue **cannot** be copied slot by slot: its elements may wrap around the end of the array. Instead, copy from `front` in order (this **unwraps the ring**), then reset `front = 0` and `rear = count - 1`. Like the stack's `grow()`, it is **O(n)** but rare.

```cpp
void ArrayQueue::grow()
{
    int newCapacity = capacity * 2;
    int* bigger = new int[newCapacity];

    // copy from front, in order (unwrap the ring)
    for (int i = 0; i < count; i++)
        bigger[i] = data[(front + i) % capacity];

    delete[] data;                      // free the old array
    data = bigger;
    capacity = newCapacity;
    front = 0;                          // queue now starts at 0
    rear = count - 1;
}
```

`enqueue(80)` on a full queue with `front = 2`:

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 11
    old["Old (cap 5)"] a["60"] b["70"] c["30"] d["40"] e["50"] space:5
    step["enqueue(80) on a full queue:"]:4 msg["copy from front in order: 30 40 50 60 70"]:7
    new["New (cap 10)"] i["30"] j["40"] k["50"] l["60"] m["70"] n["80 (new)"] o["free"] p["free"] q["free"] r["free"]

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class a,b,c,d,e,i,j,k,l,m cell
    class n active
    class o,p,q,r empty
    class old,new,step,msg plain
```

### Dequeue

**O(1):** check for underflow, read `data[front]`, advance `front` with `%`, then `count--`.

```cpp
int ArrayQueue::dequeue()
{
    if (isEmpty())
        throw runtime_error("Queue underflow.");

    int value = data[front];            // 1. read the front
    front = (front + 1) % capacity;     // 2. advance front
    count--;                            // 3. one less element
    return value;
}
```

`dequeue()` returns 30. `front = (2 + 1) % 5 = 3`. The 30 stays in memory but is ignored.

```mermaid
%%{init: {'theme': 'neutral'}}%%
block-beta
    columns 6
    space R1["rear"] space F1["front"] space:2
    l1["Before"] a1["60"] a2["free"] a3["30"] a4["40"] a5["50"]
    cap["↓ dequeue()"]:6
    space R2["rear"] space:2 F2["front"] space
    l2["After"] b1["60"] b2["free"] b3["30 (stale)"] b4["40"] b5["50"]
    msg["front: 2 → 3, count: 4 → 3"]:6
    R1 --> a1
    F1 --> a3
    R2 --> b1
    F2 --> b4

    classDef cell fill:#fff,stroke:#000,stroke-width:1.5px,color:#4a86c8
    classDef active fill:#e8e8e8,stroke:#000,stroke-width:2px,color:#4a86c8
    classDef empty fill:#f5f5f5,stroke:#666,stroke-dasharray: 4 4,color:#4a86c8
    classDef plain fill:none,stroke:none,color:#4a86c8
    class a1,a4,a5,b1,b5 cell
    class a3,b4 active
    class a2,b2,b3 empty
    class l1,l2,cap,msg,R1,F1,R2,F2 plain
```

### Peek and Print

`peek()` reads the front. `print()` starts at `front` and walks `count` steps, wrapping with `%`, so it never reads stale slots.

```cpp
int ArrayQueue::peek()
{
    if (isEmpty())
        throw runtime_error("Queue is empty.");
    return data[front];                 // look, don't remove
}

void ArrayQueue::print()
{
    for (int i = 0; i < count; i++)
        cout << data[(front + i) % capacity] << " ";
    cout << "\n";
}
```

### Using the Queue

Enqueue 10, 20, 30. `print()` shows the front first. `peek()` keeps the 10, `dequeue()` removes it.

```cpp
ArrayQueue q(5);

q.enqueue(10);
q.enqueue(20);
q.enqueue(30);

q.print();                          // 10 20 30
cout << q.peek() << "\n";           // 10, still 3
cout << q.dequeue() << "\n";        // 10, now 2
cout << q.size() << "\n";           // 2
```

### `std::queue`: Key Functions

The STL calls the rear `back()`. `pop()` returns `void`: call `front()` first. Header: `<queue>`

```cpp
queue<int> q;                  // default container: deque

q.push(10);  q.push(20);       // enqueue at the back  O(1)
q.front();   q.back();         // first / last         O(1)
q.pop();                       // dequeue (void!)      O(1)
q.size();    q.empty();        // count / empty?       O(1)

// No q[i] and no iteration: only the ends
```

---

## Part 4: Stacks and Queues in Practice

*Compare the two structures, then see them solve real problems.*

### Head-to-Head

| Aspect | Array Stack | Array Queue |
|---|---|---|
| Order | LIFO | FIFO |
| Operations | `push`, `pop`, `peek`: O(1)\* | `enqueue`, `dequeue`, `peek`: O(1)\* |
| Indexes tracked | `top` | `front`, `rear`, `count` |
| Empty when | `top == -1` | `count == 0` |
| Full when | `top == capacity - 1` | `count == capacity` |
| Needs wrap-around? | No | Yes: `% capacity` |
| Naive array version | Already O(1) | `dequeue` is O(n) |
| When it grows | Copy `0..top` | Copy from `front` (unwrap) |

\* `push` and `enqueue` are O(1) amortized, because of `grow()`.

### Practical Example: Balanced Brackets

A stack checks brackets: **push** each opener, and every closer must match the **latest** opener, which is the top of the stack. Headers: `<stack>`, `<string>`

Is `{ [ ( ) ] }` balanced? Yes. Every closer meets the matching opener on top.

```cpp
bool isBalanced(string s)
{
    stack<char> st;
    for (char c : s)
    {
        if (c == '(' || c == '[' || c == '{')
            st.push(c);                 // opening: remember it
        else if (c == ')' || c == ']' || c == '}')
        {
            if (st.empty()) return false;
            // check the match: see below
        }
    }
    return st.empty();                  // nothing left open
}
```

The matching check goes at the `// check the match` line: take the top (the latest opener), pop it off, and return `false` if it is the wrong type. If the stack is empty at the end, the brackets are balanced.

```cpp
char open = st.top();
st.pop();
if ((c == ')' && open != '(') ||
    (c == ']' && open != '[') ||
    (c == '}' && open != '{'))
    return false;                   // wrong type of bracket
```

> ### 🤔 Think About It
> Is `( [ ) ]` balanced? Why does a stack catch it?
>
> <details>
> <summary>Show the answer</summary>
>
> No. When `)` arrives, the top is `[`, not `(`. Only the most recent opening bracket may be closed: **LIFO**.
>
> </details>

### Practical Example: Print Queue

Jobs print in order, and both operations are O(1). The freed slot is reused: `rear = (2 + 1) % 3 = 0`.

This fixes the array `TaskQueue` problem from the previous session, where removing from the front was O(n).

```cpp
ArrayQueue printQueue(3);

printQueue.enqueue(101);   // job 101, rear = 0
printQueue.enqueue(102);   // job 102, rear = 1
printQueue.enqueue(103);   // job 103, rear = 2 (full)

printQueue.dequeue();      // job 101 prints, front = 1
printQueue.enqueue(104);   // reuses slot 0 (wraps)
```

### Where Each One Shows Up

| Stack (LIFO) | Queue (FIFO) |
|---|---|
| Undo / redo | Printer and task scheduling |
| Browser Back | Customer support lines |
| Function call stack | Keyboard / network buffers |
| Bracket and expression checking | Breadth-first search (BFS) |
| Depth-first search (DFS) | Round-robin CPU scheduling |

---

## Part 5: Array vs. Linked List Versions

*Both structures can be built on either base. Which one should you pick?*

### Head-to-Head

| | Array-based | Linked-list-based |
|---|---|---|
| Stack `push` / `pop` | O(1) (`push` amortized) | O(1) (at the head) |
| Queue `enqueue` / `dequeue` | O(1) (circular, amortized) | O(1) with a tail pointer |
| Capacity | Fixed, or doubles when full (O(n) resize) | Grows node by node |
| Overflow | Possible if fixed | Only if memory runs out |
| Memory per element | Just the value | Value + a pointer |
| Cache performance | Excellent (contiguous) | Poor (pointer jumping) |
| Tricky part | Index math, `% capacity` | Pointers, freeing nodes |

### Pick the Right Tool

| Prefer the Array version | Prefer the Linked List version |
|---|---|
| Maximum size is known or bounded | Size is unpredictable |
| Speed and cache performance matter | No overflow or resize pause |
| Tight memory (no pointers) | Many pushes and pops, changing size |
| Fixed-size buffers (ring buffer) | You already have a linked list |

### Golden Rules

1. Stack = LIFO. Queue = FIFO.
2. In an array stack, the end is the top: `push` and `pop` are O(1), no shifting.
3. `top = -1` means empty. Check for underflow before `pop`.
4. `pop` and `dequeue` only move an index. The old value stays until overwritten.
5. A queue that shifts on `dequeue` is O(n). Use a circular array with `% capacity`.
6. Keep a `count` to tell a full queue from an empty one.
7. A fixed array can overflow. Grow it (×2) when full: O(1) amortized. A circular queue must unwrap while copying.

### Decision Framework

| Question | Answer |
|---|---|
| Need last in, first out? | Yes → Stack |
| Need first in, first out? | Yes → Queue |
| Know the maximum size in advance? | Yes → Array version<br>No → Growing array or Linked List |
| Queue on an array? | Yes → circular array, never shift |

---

**Looking ahead:** Trees, Sorting and graph traversals. DFS uses a stack, BFS uses a queue.
