# Day 2 - Task API

## Objective
A small api that can get all tasks and a specific task, as well as create them.

## What I understand
Application structure, task item's data structure.

## What I can implement independently
Task item's data and application structure.<br/>
Simple api calls with a static list as storage space.

## Gray areas
The returned `CreatedAtAction` returned by `CreateTask` in the controller.

## Problems encountered
1. **Problem**: Application was growing in folders and files.<br/>
    **Source**: Trying too hard to mimic complexity of previous school assignments, for example writing an `async` request when the infrastructure for it wasn't even meant to exist in this project.<br/>
    **Solution**: Get back to basics, use a static list for storage, simplify requests and controller structure.

## External help
AI and documentation used to understand simple APIs used for learning, made me realize I was overthinking the project and ultimately resulted in it being appropriately tiny and simple.<br/>
Documentation of responses to understand codes and how to formulate them with things like `ProblemDetails`.

## Professional practices
Formulating responses with appropriate messages

## Self-assessment
- Conceptual understanding: 3/4
- Independent implementation: 3/4
- Debugging: 3/4