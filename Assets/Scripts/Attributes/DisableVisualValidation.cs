using System;
using Sirenix.OdinInspector.Editor;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.Attributes {
	public class DisableVisualValidationAttribute : Attribute { }

	// Somewhere in editor only code
	// #if UNITY_EDITOR
	public class DisableVisualValidationOnTreeStateUpdater : AttributeStateUpdater<DisableVisualValidationAttribute> {
		// Apply only to tree root
		public override bool CanUpdateProperty(InspectorProperty property) => 
			property.IsTreeRoot; //&&
			// Not great to use this field, but when we change it, it will remain backwards compatible for a long while;
			// we do this because we don't want to disable validation for the validator, for example - only for inspectors.
			// property.Tree.TreeIsSetupForIMGUIDrawing_TEMP_INTERNAL;

		protected override void Initialize() {
			foreach (ComponentProvider componentProvider in Property.Tree.ComponentProviders) {
				if (componentProvider is ValidationComponentProvider validationProvider) {
					// Disable all validators everywhere in this tree
					validationProvider.ValidatorLocator.CustomValidatorFilter = (Type type) => false;
				}
			}
		}
	}
	// #endif

	// Usage
	// [DisableVisualValidation]
	// public class MyComponent : MonoBehaviour { }
}


