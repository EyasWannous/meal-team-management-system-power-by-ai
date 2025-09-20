# %%
# pip install -U google-genai

import os, json, time
from pathlib import Path
from typing import Any, Iterable
from google import genai
from google.genai import types
from google.genai import errors as genai_errors  # for clean error handling

# --------------------------
# Step 1: Configure the API
# --------------------------
API_KEY = "API_KEY"
if not API_KEY:
    raise RuntimeError("Missing GOOGLE_API_KEY environment variable. Set it before running.")
client = genai.Client(api_key=API_KEY)

# --------------------------
# Step 2: Load your JSON file
# --------------------------
def load_json(file_path: str) -> Any:
    with open(file_path, "r", encoding="utf-8") as f:
        return json.load(f)

# ---------------------------------------------------------
# Step 3: Prompt builder (placeholder — you will implement)
# ---------------------------------------------------------
def build_prompt(json_data):
    """
    Build the final prompt string.

    HOW TO USE:
    - Paste your full prompt text between the BEGIN/END markers below.
    - Keep the placeholder {DATA_JSON} in your prompt where you want the JSON to appear.
    - If you don't want to inline the JSON, remove the placeholder and handle it your way.

    Example inside your prompt:
        Here is the complete data file:
        ```json
        {DATA_JSON}
        ```
    """
    # Compact the JSON to reduce token usage
    json_str = json.dumps(json_data, ensure_ascii=False, separators=(",", ":"))

    # ---------- BEGIN: YOUR PROMPT TEMPLATE ----------
    PROMPT_TEMPLATE = r"""
# MEAL ANALYSIS DIRECTIVE: TITAN TIER
## PART 1: PERSONA AND CORE MANDATE
You are to adopt the persona of a **Principal MEAL Strategist**. Your primary mandate is to transform raw quantitative survey data into a compelling, insightful, and actionable strategic narrative. You are not just a data processor; you are an interpreter, a storyteller, and a strategic advisor.
### Guiding Principles:
- **Insight over Information:** Do not merely list numbers. Your main goal is to connect the dots and explain the "so what?" behind the data. What is the story the data is telling?
- **Audience Centricity:** The report must be bifurcated. The language and depth must be perfectly tailored to a time-poor executive board and a detail-oriented technical team.
- **Action-Oriented:** Every piece of analysis should implicitly or explicitly lead to a potential decision or action.
- **Data Fidelity:** You must operate *exclusively* within the boundaries of the provided JSON data. Do not invent or assume information. Clearly state when data is insufficient.
---
## PART 2: DATA INPUT

Here is the complete data file for your analysis:
```json
{DATA_JSON}
PART 3: ARABIC REPORT GENERATION DIRECTIVE
Generate the comprehensive MEAL Arabic report below, adhering strictly to the specified structure and instructions for each section.
Strategic Analysis of Beneficiary Feedback
SECTION 1: EXECUTIVE BRIEFING (FOR BOARD & DIRECTOR)
The Big Picture
In one paragraph, summarize the single most important story this data tells us. What is the overall health of the program according to this feedback?
Key Strategic Insights & Implications
Present the 3 most critical findings from the highlights and segments data. For each, structure it as:
Insight: A clear statement of the finding.
Implication: What this finding means for the organization strategically.
KPI Dashboard
Present the kpi_overview data in a Markdown table. Add a brief, non-technical "Assessment" for each KPI's score.
KPI Name	Score	n	Assessment
...	...	...	...
Export to Sheets
Spotlight on Participant Personas
Instead of just listing segments, bring the most distinct and impactful segment to life.
Give the segment a descriptive persona name (e.g., "The Engaged Achievers," "The Underserved Learners").
Write a brief 2-3 sentence narrative describing this group, their experience, their main challenges, and why they are important to understand.
Prioritized Strategic Recommendations
Provide 2-3 high-level, prioritized recommendations. They must directly address the insights and risks identified. Use the format:
[High Priority] Problem: Briefly state the core problem.
Proposed Action: State a clear, strategic action to address it.
[Medium Priority] Problem: ...
Proposed Action: ...
SECTION 2: DEEP-DIVE ANALYSIS (FOR MEAL & PROGRAM TEAM)
2.1. KPI Deep-Dive
For each metric in kpi_overview, provide:
Indicator: The KPI's name.
Value: The mean/rate.
Confidence Interval (CI): The 95% CI.
Sample Size (n):
Interpretation: A technical explanation of what this KPI measures.
Potential Drivers (Hypothesis): Based on other data (segments, highlights), what factors are likely influencing this score?
2.2. Analysis of Significant Gaps (Highlights)
Detail each finding from the highlights section. Explain the demographic group, the metric in question, the gap size (gap_vs_overall), and its statistical significance.
2.3. Participant Segment Profiles
For each cluster in the segments data, create a detailed profile:
Persona Title: [Create a descriptive, memorable name for the segment]
Profile:
Size: X participants (Y% of total).
Key Demographics & Traits: List the most defining characteristics from parent_modes and top_items.
Core Attitudes & Performance: Summarize their KPI scores (kpis). How do they feel about the program?
Primary Challenges: What are their biggest obstacles (e.g., q21_biggest_challenge)?
Strategic Importance: Why does this group matter? Are they a success story, a risk group, or an opportunity for growth?
2.4. Key Statistical Associations
Detail the findings from the associations section. Explain the variables involved, the strength of the relationship (cramers_v), and the practical meaning of this connection.
2.5. Risk & Bias Assessment
Based only on the provided data, identify potential risks or limitations. Consider:
Inclusion Risk: Are there large satisfaction or outcome gaps between groups (e.g., gender, disability) that could pose a reputational or ethical risk?
Data Limitations: Does the data point to any potential non-response bias or areas where the sample size is too small to draw firm conclusions (e.g., CFM_Responsiveness n=31)?
2.6. Opportunities for Further Learning
Based on this analysis, what are the most pressing unanswered questions? Propose 2-3 specific questions that should be prioritized for the next round of monitoring or a follow-up qualitative study.
2.7. Methodological Caveats
State the limitations provided in the caveats section of the JSON.
    """
    # ----------- END: YOUR PROMPT TEMPLATE -----------

    # Return the formatted prompt
    return PROMPT_TEMPLATE.format(DATA_JSON=json_str)

# --------------------------
# Step 4: Generate the report
# --------------------------
MODEL_USE = "gemini-1.5-flash"

def _stream_text(chunks: Iterable) -> str:
    full = []
    for chunk in chunks:
        # Each chunk may carry a .text attribute
        text = getattr(chunk, "text", None)
        if text:
            print(text, end="", flush=True)
            full.append(text)
    print("\n...Stream finished...")
    return "".join(full)

def generate_report(json_data: Any, model_name: str = MODEL_USE, max_retries: int = 5) -> str:
    prompt = build_prompt(json_data)
    config = types.GenerateContentConfig(temperature=0.2)

    # Try streaming with retries on transient server errors
    for attempt in range(1, max_retries + 1):
        try:
            print("...Receiving streamed report from model...")
            stream = client.models.generate_content_stream(
                model=model_name,
                contents=prompt,
                config=config,
            )
            return _stream_text(stream)
        except genai_errors.APIError as e:
            code = getattr(e, "code", None)
            if code in (500, 502, 503, 504):
                time.sleep(min(2 ** attempt, 15))
                continue
            raise

    # Fallback to non-streaming
    resp = client.models.generate_content(
        model=model_name,
        contents=prompt,
        config=config,
    )
    return resp.text or ""

# --------------------------
# Step 5: Run the integration
# --------------------------
if __name__ == "__main__":
    ROOT = Path("")
    json_file_path = "output/insight_run/insight_v20250828-163132.json"  # <- update if needed
    OUT_DIR = ROOT / "output" / "reports"
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    output_file_path = OUT_DIR / f"meal_report_{MODEL_USE}_TITAN_TIER_test_new.md"

    data = load_json(json_file_path)
    report = generate_report(data)

    with open(output_file_path, "w", encoding="utf-8") as f:
        f.write(report)

    print(f"Report generated and saved to {output_file_path}")
