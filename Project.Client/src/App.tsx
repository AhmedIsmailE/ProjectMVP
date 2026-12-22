import axios from "axios";

import { useEffect, useRef, useState } from "react";
import {
  Activity,
  AlertTriangle,
  Bot,
  CheckCircle2,
  Clock3,
  FileVideo,
  MessageCircle,
  Paperclip,
  Send,
  Shield,
  Upload,
  Video,
} from "lucide-react";
import "./App.css";

interface VideoDto {
  id: number;
  originalFileName: string;
  contentType: string;
  sizeBytes: number;
  durationSeconds: number | null;
  uploadedAt: string;
}
interface EventDto {
  id: number;
  videoId: number;
  processingJobId: number;
  eventType: string;
  moduleName: string;
  externalEventId: string | null;
  incidentId: string | null;
  eventStage: string | null;
  cameraId: string | null;
  frameId: number | null;
  timestampSeconds: number | null;
  occurredAt: string;
  priority: number | string;
  description: string | null;
}
interface ChatReferenceDto {
  type: string;
  url: string;
  eventId: number | null;
  cameraId: string | null;
  frameId: number | null;
  timestampSeconds: number | null;
}

interface ChatResponseDto {
  answer: string;
  references: ChatReferenceDto[];
}

interface ChatMessage {
  id: number;
  role: "user" | "assistant";
  content: string;
  references?: ChatReferenceDto[];
}
const getPriorityLabel = (priority: number | string) => {
    if (typeof priority === "string") {
      return priority;
    }

    const priorities = ["Low", "Normal", "Medium", "High", "Critical"];

    return priorities[priority] ?? "Unknown";
  };

  const formatTimestamp = (seconds: number | null) => {
    if (seconds === null) return "--:--";

    const minutes = Math.floor(seconds / 60);
    const remainingSeconds = Math.floor(seconds % 60);

    return `${String(minutes).padStart(2, "0")}:${String(remainingSeconds).padStart(2, "0")}`;
  };
function App() {
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [question, setQuestion] = useState("");
  const [isUploading, setIsUploading] = useState(false);
  const [uploadError, setUploadError] = useState("");
  const [uploadedVideo, setUploadedVideo] = useState<VideoDto | null>(null);
  const [events, setEvents] = useState<EventDto[]>([]);
  const [eventsError, setEventsError] = useState("");
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [isSending, setIsSending] = useState(false);
  const [chatError, setChatError] = useState("");
 const handleFileChange = (file?: File) => {
  if (file) {
    setSelectedFile(file);
    setUploadedVideo(null);
    setUploadError("");
  }
};
  const handleUpload = async () => {
  if (!selectedFile) return;

  const formData = new FormData();
  formData.append("file", selectedFile);

  setIsUploading(true);
  setUploadError("");
  setUploadedVideo(null);

  try {
    const response = await axios.post<VideoDto>(
      `${import.meta.env.VITE_API_BASE_URL}/api/videos/upload`,
      formData
    );

    setUploadedVideo(response.data);
  } catch (error) {
    console.error("Video upload failed:", error);

    if (axios.isAxiosError(error)) {
      setUploadError(
        error.response?.data?.message ||
        error.response?.data ||
        error.message ||
        "Video upload failed."
      );
    } else {
      setUploadError("An unexpected error occurred.");
    }
  } finally {
    setIsUploading(false);
  }
  };
  const handleSend = async (e: React.FormEvent) => {
  e.preventDefault();

  if (!question.trim() || !uploadedVideo || isSending) return;

  const userQuestion = question.trim();

  const userMessage: ChatMessage = {
    id: Date.now(),
    role: "user",
    content: userQuestion,
  };

  setMessages((previous) => [...previous, userMessage]);
  setQuestion("");
  setIsSending(true);
  setChatError("");

  try {
    const response = await axios.post<ChatResponseDto>(
      `${import.meta.env.VITE_API_BASE_URL}/api/llm/chat`,
      {
        videoId: uploadedVideo.id,
        question: userQuestion,
        inputType: "text",
        imageBase64: null,
        imageContentType: null,
        cameraId: null,
        fromTimestampSeconds: null,
        toTimestampSeconds: null,
      }
    );

    const assistantMessage: ChatMessage = {
      id: Date.now() + 1,
      role: "assistant",
      content: response.data.answer,
      references: response.data.references,
    };

    setMessages((previous) => [...previous, assistantMessage]);
  } catch (error) {
    console.error("Chat request failed:", error);

    setChatError(
      axios.isAxiosError(error)
        ? error.response?.data?.message ||
            "Failed to get an answer from the AI service."
        : "An unexpected error occurred."
    );
  } finally {
    setIsSending(false);
  }
  };
  useEffect(() => {
  if (!uploadedVideo) {
    setEvents([]);
    setEventsError("");
    return;
  }

  let isMounted = true;

  const fetchEvents = async () => {
    try {
      const response = await axios.get<EventDto[]>(
        `${import.meta.env.VITE_API_BASE_URL}/api/videos/${uploadedVideo.id}/events`
      );

      if (isMounted) {
        setEvents(response.data);
        setEventsError("");
      }
    } catch (error) {
      console.error("Failed to fetch events:", error);

      if (isMounted) {
        setEventsError("Could not load events.");
      }
    }
  };

  fetchEvents();

  const intervalId = window.setInterval(fetchEvents, 3000);
  
  return () => {
    isMounted = false;
    window.clearInterval(intervalId);
  };
  }, [uploadedVideo]);
  return (
    <main className="app">
      <header className="topbar">
        <div className="brand">
          <div className="brand-icon">
            <Shield size={22} />
          </div>
          <div>
            <h1>Vigilume</h1>
            <span>Intelligent Surveillance</span>
          </div>
        </div>

        <div className="system-status">
          <span className="status-dot" />
          System ready
        </div>
      </header>

      <section className="page-heading">
        <div>
          <p className="eyebrow">SURVEILLANCE WORKSPACE</p>
          <h2>Video Analysis</h2>
          <p className="subtitle">
            Upload a video, review detected events, and ask your AI assistant.
          </p>
        </div>
        <div className="workspace-tag">
          <Activity size={16} />
          MVP Workspace
        </div>
      </section>

      <section className="dashboard">
        <div className="left-panel">
          <section className="panel upload-panel">
            <div className="panel-heading">
              <div className="heading-icon">
                <Video size={19} />
              </div>
              <div>
                <h3>Video source</h3>
                <p>Select a video to analyze</p>
              </div>
            </div>

            <button
              className="upload-area"
              onClick={() => fileInputRef.current?.click()}
            >
              <div className="upload-icon">
                <Upload size={23} />
              </div>
              <strong>Choose a video</strong>
              <span>MP4, AVI, MOV and other supported formats</span>
              <span className="browse-button">Browse files</span>
            </button>

            <input
              ref={fileInputRef}
              type="file"
              accept="video/*"
              hidden
              onChange={(e) => handleFileChange(e.target.files?.[0])}
            />

            {selectedFile && (
              <div className="selected-file">
                <FileVideo size={19} />
                <div className="file-info">
                  <strong>{selectedFile.name}</strong>
                  <span>
                    {(selectedFile.size / (1024 * 1024)).toFixed(2)} MB
                  </span>
                </div>
                <CheckCircle2 size={18} className="success-icon" />
              </div>
            )}
            {selectedFile && !uploadedVideo && (
            <button
              className="upload-submit-button"
              onClick={handleUpload}
              disabled={isUploading}
            >
              <Upload size={16} />
              {isUploading ? "Uploading..." : "Upload and process video"}
            </button>
          )}

          {uploadError && (
            <p className="upload-error">{uploadError}</p>
          )}

          {uploadedVideo && (
            <div className="upload-success">
              <CheckCircle2 size={17} />
              <div>
                <strong>Video uploaded successfully!</strong>
                <span>Video ID: {uploadedVideo.id}</span>
                <span>Processing will run automatically.</span>
              </div>
            </div>
          )}
            <p className="upload-note">
              Your video is uploaded and ready for processing.
            </p>
          </section>

          <section className="panel events-panel">
  <div className="panel-heading events-heading">
    <div className="heading-icon alert-heading-icon">
      <AlertTriangle size={19} />
    </div>

    <div>
      <h3>Detected events</h3>
      <p>Events found in the selected video</p>
    </div>

    <span className="event-count">{events.length}</span>
          </div>

          <div className="events-list">
            {!uploadedVideo && (
              <p className="empty-events">
                Upload a video to see detected events.
              </p>
            )}

            {uploadedVideo && events.length === 0 && !eventsError && (
              <p className="empty-events">
                No events detected yet. Processing may still be running.
              </p>
            )}

            {eventsError && (
              <p className="upload-error">{eventsError}</p>
            )}

            {events.map((event) => {
              const severity = getPriorityLabel(event.priority);

              return (
                <div className="event-item" key={event.id}>
                  <div
                    className={`severity-indicator ${severity.toLowerCase()}`}
                  />

                  <div className="event-details">
                    <strong>{event.eventType}</strong>

                    <span>
                      {event.cameraId ?? "Unknown camera"}
                      <span className="separator"> · </span>
                      <Clock3 size={12} />
                      {formatTimestamp(event.timestampSeconds)}
                    </span>

                    {event.description && (
                      <span>{event.description}</span>
                    )}
                  </div>

                  <span
                    className={`severity-badge ${severity.toLowerCase()}`}
                  >
                    {severity}
                  </span>
                </div>
              );
            })}
          </div>
        </section>
        </div>

        <section className="panel chat-panel">
          <div className="chat-header">
            <div className="chat-title">
              <div className="bot-icon">
                <Bot size={21} />
              </div>
              <div>
                <h3>AI Assistant</h3>
                <p>Ask questions about your video</p>
              </div>
            </div>
            <span className="online-label">
              <span className="status-dot" />
              Ready
            </span>
          </div>

          <div className="chat-body">
  {messages.length === 0 ? (
    <div className="welcome-message">
      <div className="welcome-icon">
        <MessageCircle size={25} />
      </div>

      <h3>How can I help you?</h3>

      <p>
        Ask me about detected events, suspicious activities, or
        anything that happened in your surveillance video.
      </p>

      <div className="suggestion-list">
        <span>Were there any fights?</span>
        <span>Summarize the detected events</span>
        <span>What happened on camera 2?</span>
      </div>
    </div>
  ) : (
    <div className="messages-list">
      {messages.map((message) => (
        <div
          key={message.id}
          className={`chat-message ${message.role}`}
        >
          <div className="message-role">
            {message.role === "user" ? "You" : "AI Assistant"}
          </div>

          <div className="message-content">
            {message.content}
          </div>
        </div>
      ))}

      {isSending && (
        <div className="chat-message assistant">
          <div className="message-role">AI Assistant</div>
          <div className="message-content">Thinking...</div>
        </div>
      )}
    </div>
  )}
</div>

{chatError && <p className="chat-error">{chatError}</p>}

          <form className="chat-input-area" onSubmit={handleSend}>
            <div className="chat-input-wrapper">
              <button
                type="button"
                className="attachment-button"
                title="Attachments coming later"
                disabled
              >
                <Paperclip size={19} />
              </button>
              <input
                value={question}
                onChange={(e) => setQuestion(e.target.value)}
                placeholder={
                  uploadedVideo
                    ? "Ask something about this video..."
                    : "Upload a video to start chatting..."
                }
                disabled={!uploadedVideo || isSending}
              />
              <button
                type="submit"
                className="send-button"
                disabled={!question.trim() || !uploadedVideo || isSending}
                aria-label="Send message"
              >
                {isSending ? "..." : <Send size={18} />}
              </button>
            </div>
            <p>AI responses will be provided by your connected LLM service.</p>
          </form>
        </section>
      </section>
    </main>
  );
}

export default App;
