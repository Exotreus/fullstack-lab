# Day 1 - Orders

## Objective
A class library with an Order and OrderLine class.<br/>
An order holds multiple order lines and calculates its own total with the inclusion of a discount.<br/>
A simple console application tests the functionality of the program.

## What I understand
Class, method, property, instantiation syntax, Total calculation, Order printing, Order and OrderLine constructors.

## What I can implement independently
The entire program.

## Gray areas
\-

## Problems encountered
1. **Problem**: Console app couldn't run.<br/>
    **Cause**: Class library was set as the executable project in solution.<br/>
    **Solution**: Set the console app as executable.
2. **Problem**: Discount caused by `-2.3` in constructor of an order properly applied as a 0% discount, but still printed as a -230% discount.<br/>
    **Cause**: `PrintOrder` function used constructor parameter rather than class property.<br/>
    **Solution**: Make the `PrintOrder` function use the class property.

## External help
AI check for optimizations suggested using `StringBuilder` rather than adding to a string in `PrintOrder`, which I had missed.

## Professional practices
Using `decimal` for monetary operations.<br/>
Proper encapsulation of classes, methods and properties.

## Self-assessment
- Conceptual understanding: 4/4
- Independent implementation: 4/4
- Debugging: 4/4