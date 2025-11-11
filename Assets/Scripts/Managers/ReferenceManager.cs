using CTNOriginals.PlatformReplayer.Player;
using CTNOriginals.PlatformReplayer.UI;
using CTNOriginals.PlatformReplayer.Utilities;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class ReferenceManager : Singleton<ReferenceManager> {
		public enum EGameState {
			Initializing,
			Playing,
			Rewinding,
			Finished,
		}

		[FoldoutGroup("State")]
		[SerializeField] private bool testWebBuild;
		[FoldoutGroup("State")]
		[ReadOnly] public bool IsWebBuild;

		[FoldoutGroup("State")]
		public EGameState GameState = EGameState.Initializing;

		[FoldoutGroup("Player")]
		public PlayerController PlayerController;
		[FoldoutGroup("Player")]
		public Transform ReplayerHolder;
		[FoldoutGroup("Player")]
		public GameObject PlayerRecordingPrefab;
		[FoldoutGroup("Player")]
		public Vector2 PlayerStartPosition;

		[FoldoutGroup("Audio")]
		public AudioSource AudioSource;
		[FoldoutGroup("Audio")]
		public AudioClip MusicClip;
		[FoldoutGroup("Audio")]
		public AudioClip MusicClipReverse;

		public TMP_Text TimerText;
		[Space]
		public ScrollRect DebugPanel;
		public GameObject DebugLinePrefab;

		protected override void Awake() {
			base.Awake();
			if (!Application.isEditor) {
				this.testWebBuild = false;
			}
			this.IsWebBuild = this.testWebBuild || Application.platform == RuntimePlatform.WebGLPlayer;
		}

		private void Start() {
			this.PlayerStartPosition = this.PlayerController.transform.position;
		}
	}
}
