When we talk about pointer types in C#, we can see that they are variables that store the memory address of another variable, or they can also store a value.
But when we look at other coding languages like C and C++, we can see that they follow the same rules as C#. But when we want to declare this we will use * 
operator mixed with int* to declare it and to also allow for direct memory manipulation by doing this, which is very useful to use in scenarios like to work
With, let's say like low-level memory structure, or we can say to allow for interoperating with code that is unmanaged, or we can also lastly for optimizing 
the performance of any critical operations to allow us to manipulate large arrays when needed. This is done because when we look at pointers in C# we can see that
This bypasses safety and also the memory management features, and this problem can also lead to things like memory corruption or even security gaps or there 
It is a behavior issue with unpredictable outcomes if not used correctly. So, knowing this, we can see that we will place pointers in an unsafe context, meaning that this means that this will be placed outside of the safety guarantee that .NET runtime provides, and that this code performs operations outside of them.
