using System.Collections.Generic;
using System.Reflection;
using CTNOriginals.PlatformReplayer.UI;
using CTNOriginals.PlatformReplayer.Utilities;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class DebugManager : Singleton<DebugManager> {
		[System.Serializable]
		public class CFieldRef {
			private const BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;

			[HideInInspector]
			public object Instance;
			[HideInInspector]
			public string FieldName;

			public System.Type ValueType {
				get {
					return Instance.GetType()
					.GetField(this.FieldName, bindingFlags)
					.GetType();
				}
			}

			[ShowInInspector, LabelText("@FieldName"), HideLabel]
			public object Value {
				get {
					return Instance.GetType()
					.GetField(this.FieldName, bindingFlags)
					.GetValue(Instance);
				}
			}

			public string ValueString {
				get {
					return System.String.Format("{0}", this.Value);
				}
			}

			public CFieldRef(object inst, string field) {
				this.Instance = inst;
				this.FieldName = field;
			}
		}

		public void RegisterField(object obj, string fieldName) {
			if (!ReferenceManager.Instance.DebugPanel.gameObject.activeInHierarchy) {
				return;
			}

			CFieldRef newRef = new CFieldRef(obj, fieldName);
			
			GameObject debugLineObj = Instantiate(ReferenceManager.Instance.DebugLinePrefab, ReferenceManager.Instance.DebugPanel.content);
			DebugLine debugLine = debugLineObj.GetComponent<DebugLine>();

			debugLine.FieldRef = newRef;
		}
	}
}
