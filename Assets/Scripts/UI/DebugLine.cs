using System;
using CTNOriginals.PlatformReplayer.Managers;
using TMPro;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.UI {
	public class DebugLine : MonoBehaviour {
		public DebugManager.CFieldRef FieldRef;
		
		[SerializeField]
		private TMP_Text fieldText;
		[SerializeField]
		private TMP_Text valueText;

		private string valueColor;

		public string Field {
			get {
				return this.fieldText.text;
			}
			set {
				string format = "";

				for (int i = 0; i < value.Length; i++) {
					char c = value[i];

					if (i == 0) {
						format += c.ToString().ToUpper();
					} else if (Char.IsUpper(c)) {
						format += " " + c;
					} else {
						format += c;
					}
				}

				this.fieldText.text = format;
			}
		}
		public string Value {
			get {
				return this.valueText.text;
			}
			set {
				this.valueText.text = $"<color={this.valueColor}>{value}</color>";
			}
		}

		private void Start() {
			this.Field = this.FieldRef.FieldName;
			
			object val = FieldRef.Value;

			if (val is float) {
				this.valueColor = "#9CDCFE";
			} else if (val is int) {
				this.valueColor = "#4EC9B0";
			} else if (val is string) {
				this.valueColor = "#ce9178";
			} else if (val is bool) {
				this.valueColor = "#569cd6";
			} else {
				this.valueColor = "#ffffff";
			}
		}

		private void Update() {
			this.Value = this.FieldRef.ValueString;
		}
	}
}
