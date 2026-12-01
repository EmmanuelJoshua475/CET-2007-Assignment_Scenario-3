---
name: course-uml
description: Derive and check C# class and sequence diagrams from a course brief or an existing design using the CET2007 notation. Use for designing a multi-class system, tracing a core workflow, or comparing a diagram with the final implementation.
---

# Class and sequence diagrams for CET2007

Use one-based PDF pages. Begin with the scenario's actors, persistent records, operations and rules. Identify one observable outcome that a user initiates. Record any choice that the brief leaves to the designer. The BankBranch example derives classes, operations and bounds from prose (Week 1 pp. 31–40). The bank's ten-employee bound applies only to that example.

## Draw the static structure

1. Put the class name at the top, then data and operations in separate compartments. Write attributes as `name : Type` and operations as `Name(arg : Type) : ReturnType`. Show important parameterised constructors without a return type. Use `+` for public and `−` for private. Copy spelling, parameter order and types from the design. Label a view as selected members when omitting low-level helpers (Week 1 pp. 19, 27–30, 36–40).
2. Read a relationship from its source. A temporary parameter, creation or method call supports a dashed dependency pointing at the supplier. A retained reference supports a solid association, with an open arrow at a navigable end. Bidirectionality requires evidence of access both ways. Place multiplicity beside the class being counted. Check, for example, whether zero objects are allowed before using `1..*` (Week 1 pp. 17–21).
3. Use a solid line and hollow triangle pointing to a base class for inheritance. Use a dashed line and hollow triangle pointing to an interface for implementation. Mark abstract classes and interfaces with their stereotypes. A subclass can inherit shared members and override a specific operation. The taught Shape and IColorable example shows both relationships (Week 2 pp. 17–19, Week 3 pp. 18–31).
4. Use a hollow diamond at a whole for independently existing parts and a filled diamond for parts with a dependent lifetime. Code that simply retains a reference usually supports a plain association. The fleet/car/engine example illustrates the ownership test (Week 2 pp. 20–23).
5. Spread a large diagram across named views if necessary. Repeat a class at a view boundary with the same spelling. Make relationships readable without crossing class compartments.

## Trace an interaction

Start with the user's goal. Lay out the actor and participating objects across the top. Put dashed lifelines underneath and arrange messages in execution order from top to bottom. Use a solid arrow towards the receiver for a call and a dashed return towards its caller for a meaningful result. Optional narrow bars identify the active portion of a lifeline. Give success and failure their own labelled paths when both need explanation (Week 2 pp. 24–28).

Trace one real input through the public entry point. Follow the receiver of each method call. Keep significant validations, state changes, persistence and user-visible results. Combine routine prompting into the initial interaction. Week 2 pp. 26–28 illustrate this reduction with login and registration.

## Verify and deliver

With the finished code open, check each named operation, type, access level, override and implements/extends relationship. For stored references, check which end holds the reference and whether the collection may be empty. If storage uses an identifier, identify the logical link explicitly. Follow the chosen workflow through a test or debugger and confirm that a refusal or exception stops the later success messages. Week 9 pp. 40–51 and Week 10 pp. 47–50 show how to follow actual calls.

Place each diagram in Word at its intended reading size. Check the rendered pages: names and messages fit, dashed lines remain distinct, hollow and filled arrowheads are recognisable, multiplicities sit next to the right class and no connector crosses a label.

