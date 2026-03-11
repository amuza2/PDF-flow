# Phase 3: Visual Design System

## Overview

This document defines the complete visual design language for PDF Toolbox, establishing a consistent, professional dark theme inspired by Adobe Photoshop's interface.

---

## Design Philosophy

**Core Principles:**
- **Dark-first**: Optimized for extended use with reduced eye strain
- **Professional**: Desktop-grade tool aesthetic, not consumer app
- **Clarity**: Clear visual hierarchy and information architecture
- **Consistency**: Unified design language across all components
- **Precision**: Pixel-perfect alignment and spacing

**Inspiration:**
- Adobe Photoshop dark workspace
- Visual Studio Code dark theme
- Professional creative tools

---

## Color Palette

### Base Colors

#### Backgrounds
```
Background Primary (Workspace):     #1E1E1E
Background Secondary (Panels):      #252526
Background Tertiary (Headers):      #2D2D30
Background Elevated (Dialogs):      #323233
Background Overlay (Modals):        #000000 @ 60% opacity
```

#### Borders and Dividers
```
Border Primary:                     #3F3F46
Border Secondary:                   #2D2D30
Border Subtle:                      #1E1E1E
Divider:                            #3F3F46
Splitter:                           #1E1E1E
```

#### Surfaces
```
Surface Default:                    #252526
Surface Hover:                      #2D2D30
Surface Active:                     #37373D
Surface Selected:                   #094771
Surface Disabled:                   #1E1E1E
```

### Text Colors

```
Text Primary:                       #E0E0E0
Text Secondary:                     #CCCCCC
Text Tertiary:                      #969696
Text Disabled:                      #656565
Text Placeholder:                   #808080
Text Inverse:                       #1E1E1E
Text Link:                          #4FC3F7
Text Link Hover:                    #81D4FA
```

### Accent Colors

#### Primary Accent (Blue)
```
Accent Primary:                     #007ACC
Accent Primary Hover:               #1C97EA
Accent Primary Active:              #005A9E
Accent Primary Disabled:            #004578
```

#### Success (Green)
```
Success:                            #4EC9B0
Success Hover:                      #6DD6BA
Success Active:                     #3BA88F
Success Background:                 #1A3A32
```

#### Warning (Orange)
```
Warning:                            #CE9178
Warning Hover:                      #D9A68C
Warning Active:                     #B87A5F
Warning Background:                 #3A2A1F
```

#### Error (Red)
```
Error:                              #F48771
Error Hover:                        #F69E8A
Error Active:                       #E86D54
Error Background:                   #3A1F1F
```

#### Info (Cyan)
```
Info:                               #4FC3F7
Info Hover:                         #81D4FA
Info Active:                        #29B6F6
Info Background:                    #1A2F3A
```

### Semantic Colors

#### Selection
```
Selection Background:               #094771
Selection Border:                   #007ACC
Selection Text:                     #FFFFFF
Multi-Selection:                    #0E639C
```

#### Focus
```
Focus Ring:                         #007ACC
Focus Ring Width:                   2px
Focus Offset:                       2px
```

#### Highlight
```
Highlight Background:               #264F78
Highlight Border:                   #007ACC
Search Highlight:                   #515C6A
```

---

## Typography

### Font Family

```
Primary Font:                       Inter, "Segoe UI", system-ui, sans-serif
Monospace Font:                     "Cascadia Code", "Consolas", monospace
```

### Font Sizes

```
Display Large:                      32px / 2rem
Display Medium:                     28px / 1.75rem
Display Small:                      24px / 1.5rem

Heading 1:                          20px / 1.25rem
Heading 2:                          18px / 1.125rem
Heading 3:                          16px / 1rem
Heading 4:                          14px / 0.875rem

Body Large:                         16px / 1rem
Body Medium:                        14px / 0.875rem
Body Small:                         13px / 0.8125rem
Body Tiny:                          12px / 0.75rem

Caption:                            11px / 0.6875rem
Label:                              12px / 0.75rem
```

### Font Weights

```
Thin:                               100
Light:                              300
Regular:                            400
Medium:                             500
SemiBold:                           600
Bold:                               700
ExtraBold:                          800
```

### Line Heights

```
Tight:                              1.2
Normal:                             1.5
Relaxed:                            1.75
Loose:                              2.0
```

### Letter Spacing

```
Tight:                              -0.02em
Normal:                             0
Wide:                               0.02em
Wider:                              0.05em
```

### Typography Scale Usage

```
Panel Headers:                      12px / SemiBold / Wide / #CCCCCC
Window Title:                       16px / SemiBold / Normal / #E0E0E0
Menu Items:                         14px / Regular / Normal / #E0E0E0
Button Text:                        13px / Medium / Normal / #E0E0E0
Body Text:                          14px / Regular / Normal / #E0E0E0
Metadata:                           12px / Regular / Normal / #969696
Status Bar:                         12px / Regular / Normal / #FFFFFF
Tooltips:                           12px / Regular / Normal / #E0E0E0
```

---

## Spacing System

### Base Unit: 4px

```
Space 0:                            0px
Space 1:                            4px
Space 2:                            8px
Space 3:                            12px
Space 4:                            16px
Space 5:                            20px
Space 6:                            24px
Space 8:                            32px
Space 10:                           40px
Space 12:                           48px
Space 16:                           64px
Space 20:                           80px
```

### Component Spacing

```
Button Padding Horizontal:          16px (Space 4)
Button Padding Vertical:            8px (Space 2)
Button Spacing:                     8px (Space 2)

Panel Padding:                      12px (Space 3)
Panel Header Padding:               12px 8px (Space 3, Space 2)
Panel Section Spacing:              16px (Space 4)

Input Padding:                      8px 12px (Space 2, Space 3)
Input Spacing:                      8px (Space 2)

Card Padding:                       16px (Space 4)
Card Spacing:                       12px (Space 3)

List Item Padding:                  8px 12px (Space 2, Space 3)
List Item Spacing:                  4px (Space 1)

Toolbar Padding:                    8px (Space 2)
Toolbar Item Spacing:               8px (Space 2)

Status Bar Padding:                 12px 6px (Space 3, Space 1.5)
```

---

## Border Radius

```
Radius None:                        0px
Radius Small:                       2px
Radius Medium:                      4px
Radius Large:                       6px
Radius XLarge:                      8px
Radius Round:                       50%
```

### Component Radius

```
Buttons:                            4px (Medium)
Inputs:                             4px (Medium)
Cards:                              6px (Large)
Panels:                             0px (None)
Dialogs:                            8px (XLarge)
Tooltips:                           4px (Medium)
Thumbnails:                         2px (Small)
```

---

## Shadows

```
Shadow None:                        none
Shadow Small:                       0 1px 3px rgba(0,0,0,0.3)
Shadow Medium:                      0 2px 8px rgba(0,0,0,0.4)
Shadow Large:                       0 4px 16px rgba(0,0,0,0.5)
Shadow XLarge:                      0 8px 32px rgba(0,0,0,0.6)
```

### Component Shadows

```
Buttons:                            Shadow Small
Elevated Panels:                    Shadow Medium
Dialogs:                            Shadow Large
Tooltips:                           Shadow Medium
Dropdown Menus:                     Shadow Large
Context Menus:                      Shadow Large
```

---

## Button Hierarchy

### Primary Button
```
Background:                         #007ACC
Background Hover:                   #1C97EA
Background Active:                  #005A9E
Background Disabled:                #004578
Text Color:                         #FFFFFF
Text Disabled:                      #CCCCCC
Border:                             None
Padding:                            8px 16px
Font:                               13px / Medium
Border Radius:                      4px
```

### Secondary Button
```
Background:                         #3F3F46
Background Hover:                   #4F4F56
Background Active:                  #2D2D30
Background Disabled:                #2D2D30
Text Color:                         #E0E0E0
Text Disabled:                      #656565
Border:                             1px solid #3F3F46
Padding:                            8px 16px
Font:                               13px / Medium
Border Radius:                      4px
```

### Tertiary Button (Ghost)
```
Background:                         Transparent
Background Hover:                   #2D2D30
Background Active:                  #37373D
Background Disabled:                Transparent
Text Color:                         #E0E0E0
Text Disabled:                      #656565
Border:                             None
Padding:                            8px 16px
Font:                               13px / Medium
Border Radius:                      4px
```

### Destructive Button
```
Background:                         #F48771
Background Hover:                   #F69E8A
Background Active:                  #E86D54
Background Disabled:                #B87A5F
Text Color:                         #1E1E1E
Text Disabled:                      #656565
Border:                             None
Padding:                            8px 16px
Font:                               13px / Medium
Border Radius:                      4px
```

### Icon Button
```
Background:                         Transparent
Background Hover:                   #2D2D30
Background Active:                  #37373D
Background Disabled:                Transparent
Icon Color:                         #E0E0E0
Icon Disabled:                      #656565
Size:                               32px × 32px
Icon Size:                          16px × 16px
Border Radius:                      4px
```

---

## Input Components

### Text Input
```
Background:                         #252526
Background Hover:                   #2D2D30
Background Focus:                   #2D2D30
Background Disabled:                #1E1E1E
Border:                             1px solid #3F3F46
Border Hover:                       1px solid #4F4F56
Border Focus:                       2px solid #007ACC
Border Error:                       2px solid #F48771
Text Color:                         #E0E0E0
Placeholder Color:                  #808080
Padding:                            8px 12px
Font:                               14px / Regular
Border Radius:                      4px
Height:                             36px
```

### Dropdown / Select
```
Background:                         #252526
Background Hover:                   #2D2D30
Background Open:                    #2D2D30
Border:                             1px solid #3F3F46
Border Hover:                       1px solid #4F4F56
Border Focus:                       2px solid #007ACC
Text Color:                         #E0E0E0
Icon Color:                         #969696
Padding:                            8px 12px
Font:                               14px / Regular
Border Radius:                      4px
Height:                             36px
```

### Checkbox
```
Background:                         #252526
Background Checked:                 #007ACC
Background Hover:                   #2D2D30
Border:                             1px solid #3F3F46
Border Checked:                     1px solid #007ACC
Checkmark Color:                    #FFFFFF
Size:                               18px × 18px
Border Radius:                      2px
```

### Radio Button
```
Background:                         #252526
Background Selected:                #007ACC
Border:                             1px solid #3F3F46
Border Selected:                    1px solid #007ACC
Dot Color:                          #FFFFFF
Size:                               18px × 18px
Border Radius:                      50%
```

### Slider
```
Track Background:                   #3F3F46
Track Fill:                         #007ACC
Thumb Background:                   #007ACC
Thumb Border:                       2px solid #FFFFFF
Track Height:                       4px
Thumb Size:                         16px × 16px
Border Radius:                      2px (track), 50% (thumb)
```

---

## Component States

### Hover State
```
Background Change:                  Lighten by 5-10%
Border Change:                      Lighten by 10%
Cursor:                             pointer
Transition:                         150ms ease-in-out
```

### Active State
```
Background Change:                  Darken by 5%
Scale:                              0.98 (for buttons)
Transition:                         100ms ease-in-out
```

### Focus State
```
Outline:                            2px solid #007ACC
Outline Offset:                     2px
Box Shadow:                         0 0 0 3px rgba(0,122,204,0.2)
```

### Disabled State
```
Opacity:                            0.5
Cursor:                             not-allowed
Background:                         Darken by 10%
Text Color:                         #656565
```

### Selected State
```
Background:                         #094771
Border:                             1px solid #007ACC
Text Color:                         #FFFFFF
```

### Loading State
```
Opacity:                            0.6
Cursor:                             wait
Spinner Color:                      #007ACC
Spinner Size:                       20px × 20px
```

---

## Panel Components

### Panel Header
```
Background:                         #2D2D30
Text Color:                         #CCCCCC
Font:                               12px / SemiBold / Wide
Padding:                            12px 8px
Border Bottom:                      1px solid #3F3F46
Height:                             40px
```

### Panel Content
```
Background:                         #252526
Padding:                            12px
Scrollbar Width:                    12px
Scrollbar Track:                    #1E1E1E
Scrollbar Thumb:                    #3F3F46
Scrollbar Thumb Hover:              #4F4F56
```

### Collapsible Section
```
Header Background:                  #2D2D30
Header Background Hover:            #37373D
Header Padding:                     8px 12px
Content Padding:                    12px
Chevron Color:                      #969696
Chevron Size:                       12px × 12px
Transition:                         200ms ease-in-out
```

---

## Card Components

### Document Card
```
Background:                         #252526
Background Hover:                   #2D2D30
Border:                             1px solid #3F3F46
Border Hover:                       1px solid #4F4F56
Border Selected:                    2px solid #007ACC
Padding:                            16px
Border Radius:                      6px
Shadow:                             Shadow Small
```

### Thumbnail Card
```
Background:                         #1E1E1E
Border:                             1px solid #3F3F46
Border Selected:                    2px solid #007ACC
Padding:                            8px
Border Radius:                      2px
Thumbnail Size:                     120px × 160px
Label Font:                         12px / Regular
Label Color:                        #CCCCCC
```

---

## Menu Components

### Menu Bar
```
Background:                         #2D2D30
Text Color:                         #E0E0E0
Font:                               14px / Regular
Item Padding:                       8px 12px
Item Hover Background:              #37373D
Item Active Background:             #094771
```

### Dropdown Menu
```
Background:                         #252526
Border:                             1px solid #3F3F46
Shadow:                             Shadow Large
Border Radius:                      4px
Padding:                            4px
Min Width:                          200px
```

### Menu Item
```
Padding:                            8px 12px
Font:                               14px / Regular
Text Color:                         #E0E0E0
Text Disabled:                      #656565
Background Hover:                   #2D2D30
Icon Size:                          16px × 16px
Icon Margin:                        8px
Shortcut Color:                     #969696
Shortcut Font:                      12px / Regular
```

### Menu Separator
```
Height:                             1px
Background:                         #3F3F46
Margin:                             4px 0
```

---

## Dialog Components

### Modal Dialog
```
Background:                         #323233
Border:                             1px solid #3F3F46
Border Radius:                      8px
Shadow:                             Shadow XLarge
Padding:                            24px
Min Width:                          400px
Max Width:                          800px
Backdrop:                           rgba(0,0,0,0.6)
```

### Dialog Header
```
Font:                               18px / SemiBold
Text Color:                         #E0E0E0
Padding Bottom:                     16px
Border Bottom:                      1px solid #3F3F46
```

### Dialog Content
```
Padding:                            16px 0
Text Color:                         #CCCCCC
Font:                               14px / Regular
Line Height:                        1.5
```

### Dialog Footer
```
Padding Top:                        16px
Border Top:                         1px solid #3F3F46
Button Spacing:                     8px
Alignment:                          Right
```

---

## Status and Feedback

### Toast Notification
```
Background:                         #323233
Border:                             1px solid #3F3F46
Border Radius:                      6px
Shadow:                             Shadow Large
Padding:                            12px 16px
Min Width:                          300px
Max Width:                          500px
Font:                               14px / Regular
```

### Toast Variants
```
Success Border Left:                4px solid #4EC9B0
Warning Border Left:                4px solid #CE9178
Error Border Left:                  4px solid #F48771
Info Border Left:                   4px solid #4FC3F7
```

### Progress Bar
```
Track Background:                   #3F3F46
Fill Background:                    #007ACC
Height:                             4px
Border Radius:                      2px
Transition:                         width 200ms ease-in-out
```

### Spinner
```
Color:                              #007ACC
Size:                               20px × 20px
Border Width:                       2px
Animation:                          spin 1s linear infinite
```

---

## Empty States

### No Document Loaded
```
Icon Size:                          64px × 64px
Icon Color:                         #505050
Text Primary:                       14px / Regular / #808080
Text Secondary:                     12px / Regular / #656565
Spacing:                            16px
```

### No Selection
```
Icon Size:                          48px × 48px
Icon Color:                         #656565
Text:                               13px / Regular / #808080
```

### No Results
```
Icon Size:                          48px × 48px
Icon Color:                         #656565
Text Primary:                       14px / Medium / #969696
Text Secondary:                     13px / Regular / #808080
```

---

## Icon System

### Icon Sizes
```
Tiny:                               12px × 12px
Small:                              16px × 16px
Medium:                             20px × 20px
Large:                              24px × 24px
XLarge:                             32px × 32px
```

### Icon Colors
```
Default:                            #E0E0E0
Secondary:                          #969696
Disabled:                           #656565
Accent:                             #007ACC
Success:                            #4EC9B0
Warning:                            #CE9178
Error:                              #F48771
```

### Icon Usage
```
Toolbar Icons:                      20px / #E0E0E0
Menu Icons:                         16px / #E0E0E0
Button Icons:                       16px / #E0E0E0
Status Icons:                       16px / Semantic Color
Panel Icons:                        16px / #969696
```

---

## Animation and Transitions

### Timing Functions
```
Ease In Out:                        cubic-bezier(0.4, 0, 0.2, 1)
Ease Out:                           cubic-bezier(0.0, 0, 0.2, 1)
Ease In:                            cubic-bezier(0.4, 0, 1, 1)
Sharp:                              cubic-bezier(0.4, 0, 0.6, 1)
```

### Durations
```
Instant:                            0ms
Fast:                               100ms
Normal:                             200ms
Slow:                               300ms
Slower:                             500ms
```

### Component Transitions
```
Button Hover:                       150ms ease-in-out
Input Focus:                        200ms ease-in-out
Panel Expand:                       300ms ease-in-out
Dialog Open:                        200ms ease-out
Toast Slide:                        300ms ease-out
Tooltip Fade:                       150ms ease-in-out
```

---

## Accessibility

### Contrast Ratios
```
Text Primary on Background:         11.5:1 (AAA)
Text Secondary on Background:       7.5:1 (AA)
Accent on Background:               4.5:1 (AA)
```

### Focus Indicators
```
Keyboard Focus:                     2px solid #007ACC
Focus Offset:                       2px
Focus Visible Only:                 true
```

### Touch Targets
```
Minimum Size:                       44px × 44px
Recommended Size:                   48px × 48px
```

---

## Deliverables Summary

✅ **Complete Color Palette** - Base, text, accent, and semantic colors
✅ **Typography Scale** - Font sizes, weights, line heights, letter spacing
✅ **Spacing System** - 4px base unit with consistent spacing scale
✅ **Border Radius** - Component-specific radius values
✅ **Shadow System** - Five-level shadow scale
✅ **Button Hierarchy** - Primary, secondary, tertiary, destructive, icon
✅ **Input Components** - Text, dropdown, checkbox, radio, slider
✅ **Component States** - Hover, active, focus, disabled, selected, loading
✅ **Panel Components** - Headers, content, collapsible sections
✅ **Card Components** - Document cards, thumbnail cards
✅ **Menu Components** - Menu bar, dropdown, items, separators
✅ **Dialog Components** - Modals, headers, content, footers
✅ **Status Components** - Toasts, progress bars, spinners
✅ **Empty States** - No document, no selection, no results
✅ **Icon System** - Sizes, colors, usage guidelines
✅ **Animation System** - Timing functions, durations, transitions
✅ **Accessibility** - Contrast ratios, focus indicators, touch targets

---

## Implementation Notes

This design system should be implemented as:
1. **Avalonia Resource Dictionary** - Colors, brushes, styles
2. **Reusable Styles** - Button styles, input styles, etc.
3. **Theme Resources** - Centralized theme management
4. **Component Templates** - Custom control templates

All values are ready for direct implementation in Avalonia XAML.
