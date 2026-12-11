# Day 6 - Event Registration API

## Objective
Simple API for a user to create (and get) events with a DTO in place to enforce validation of request bodies.

## What I understand
How to write a DTO, DataAnnotations

## What I can implement independently
DTOs

## Gray areas
Manual validation with ModelState thing

## Problems encountered
1. **Problem**: `StartDate` defaulted to `0001-01-01T00:00:00`<br/>
    **Cause**: Old default value in DTO still there<br/>
    **Solution**: Remove default value of `StartDate`, make nullable and use `!.Value`

## External help
AI was used for my inability to figure out how to throw a 400 when the post request wasn't properly formatted:
```
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options => {
    options.SuppressModelStateInvalidFilter = true;
});
```
and
```
if (!ModelState.IsValid) {
    return ValidationProblem(ModelState);
}
```

## Professional practices
Ensured the `StartDate` of an `Event` is nullable in the DTO.

## Self-assessment
- Conceptual understanding: 4/4
- Independent implementation: 3/4
- Debugging: 4/4