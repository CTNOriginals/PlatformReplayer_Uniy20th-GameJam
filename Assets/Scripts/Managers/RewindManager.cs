using CTNOriginals.PlatformReplayer.Attributes.Composite;
using CTNOriginals.PlatformReplayer.Player;
using CTNOriginals.PlatformReplayer.Utilities;
using Sirenix.OdinInspector;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class RewindManager : Singleton<RewindManager> {
		[ConfigGroup, InlineProperty, SerializeField]
		[Tooltip("The amoutn of time between each frame while rewinding.\nThe value is lerped between the min and max, where max will be the value at the very last frame")]
		private MinMax<float> rewindTime;
		// [ConfigGroup, SerializeField]
		// private float rewindTimeMin;
		// [ConfigGroup, SerializeField]
		// private float rewindTimeMax;

		[ConfigGroup, SerializeField]
		private AnimationCurve rewindTimeCurve;

		[Space]

		[ConfigGroup, InlineProperty, SerializeField]
		[Tooltip("The time factor will be halved and the curve will be evaluated twice, one for down, the next for reverse up into negative pitch.")]
		private SCurveTime audioReverseCurve;
		[ConfigGroup, Range(0, 0.5f), SerializeField]
		[Tooltip(@"This will dictate how detauled the audio reverse is.
			if this value is 0.1f and the time factor of the curve 1.0f, the pitch will be adjusted 10 times.
			In other words, this value is how many seconds each step takes.
		")]
		private float audioReverseTimeStep;
		[ConfigGroup, Range(0, -3), SerializeField]
		private float audioMaxReversePitch;

		[FoldoutGroup("Debug"), Range(0, 100), SerializeField] private int D_index;
		[FoldoutGroup("Debug"), Range(-1, 1), SerializeField] private int D_dir;
		[FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_timeSteps;
		[FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_steps;
		[FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_prog;
		[FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_pitch;
		[FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_progress;
		[FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_progressCurve;
		[FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_waitTime;

		RecorderManager recorder => RecorderManager.Instance;
		ReferenceManager.EGameState gameState => ReferenceManager.Instance.GameState;
		PlayerController player => ReferenceManager.Instance.PlayerController;

		private void Start() {
			this.audioMaxReversePitch = (ReferenceManager.Instance.IsWebBuild) ? Mathf.Abs(this.audioMaxReversePitch) : this.audioMaxReversePitch;
		}

		private void Update() {
			if (gameState != ReferenceManager.EGameState.Playing) {
				return;
			}

			if (Input.GetKeyDown(KeyCode.R)) {
				this.DoRewind();
			}
		}

		public void DoRewind() {
			ReferenceManager.Instance.GameState = ReferenceManager.EGameState.Rewinding;

			this.recorder.CreateReplayer();

			this.player.gameObject.SetActive(false);

			// StartCoroutine(this.recorder.Rewind());
			this.recorder.Replay();
		}

		private float GetPitch(int step, int dir) {
			D_steps = this.audioReverseTimeStep * step;
			D_prog = (this.audioReverseCurve.TimeFactor / 100) * D_steps * 100;
			D_pitch = (this.audioReverseCurve.GetValue(D_prog) * dir);

			if (ReferenceManager.Instance.IsWebBuild) {
				D_pitch = Mathf.Clamp01(D_pitch);
			}

			return D_pitch;
		}

		private void OnValidate() {
			this.GetPitch(D_index, D_dir);
		}
	}
}
