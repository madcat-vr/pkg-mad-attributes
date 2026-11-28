# Mad Attributes

A set of attributes and property drawers that extend the Unity Inspector.

## Installation

In Unity, open **Window → Package Manager**, click **+ → Add package from git URL...** and enter:

```
https://github.com/madcat-vr/pkg-mad-attributes.git
```

Or add it to `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.madcat-vr.mad-attributes": "https://github.com/madcat-vr/pkg-mad-attributes.git"
  }
}
```

## Attributes

All attributes live in the `MadCat.MadAttributes` namespace.

### SlimArray

Draws an array or list that holds zero or one element as a single compact line instead of the default foldout list. This suits fields that are usually empty or hold one value but sometimes need more.

```csharp
using System.Collections.Generic;
using MadCat.MadAttributes;
using UnityEngine;

public class Example : MonoBehaviour
{
    [SlimArray] public int[] values;
    [SlimArray] public List<Color> colors;
    [SlimArray(label: false)] public string[] tags;
}
```

- **Empty:** shows `<empty>` with **+** and **−** buttons.
- **One element:** shows the element inline. **+** adds a second element and switches to the regular list view; **−** clears the array.
- **Two or more elements:** draws the regular Unity list.
- `label` (default `true`): set to `false` to hide the field label so the slim field takes the full width.

With multiple objects selected, the slim view is used only when every selected object has at most one element.

**Requirements:** the drawer needs Unity 6 (6000.0) or newer, because it relies on `PropertyAttribute(applyToCollection)`. On older versions the attribute compiles but the default Inspector is used.

## Samples

Import **Attributes Overview** from the package's **Samples** tab in the Package Manager. It contains a scene with a `SlimArrayDemo` component showing `SlimArray` on int, `Color` and string arrays.
