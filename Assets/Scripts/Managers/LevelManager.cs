using CTNOriginals.PlatformReplayer.Attributes.Composite;
using CTNOriginals.PlatformReplayer.Utilities;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class LevelManager : Singleton<LevelManager> {
		[ConfigGroup, SerializeField]
		private float skyRotationMult;
		[ConfigGroup, SerializeField]
		private float skyRotationStart;


		private void Start() {
			this.skyRotationStart = RenderSettings.skybox.GetFloat("_Rotation");
		}

		private void Update() {
			float prog = TimeManager.Instance.Progress;
			float rot = Mathf.Lerp(0, 360 * this.skyRotationMult, prog);

			RenderSettings.skybox.SetFloat("_Rotation", rot + this.skyRotationStart);
		}
	}
}
