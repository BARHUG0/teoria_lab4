import { useEffect, useState } from "react";

interface Node {
  id: string;
  label: string;
}

interface Edge {
  id: string;
  source: string;
  target: string;
}

interface RegexResponse {
  original: string;
  formatted: string;
  postfix: string;
  simplifiedPostfix: string;
  nodes: Node[];
  edges: Edge[];
}

export function useRegexFetch(regex: string): RegexResponse | null {
  const [regexResponse, setRegexResponse] = useState<RegexResponse | null>(
    null,
  );

  useEffect(() => {
    if (!regex) return;

    const fetchRegex = async () => {
      const response = await fetch("http://localhost:5073/regex", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ regex }),
      });

      if (!response.ok) {
        console.log(`Error ${response.status}: ${response.statusText}`);
        return;
      }

      const responseJson = await response.json();

      setRegexResponse(responseJson);
    };

    fetchRegex();
  }, [regex]);

  return regexResponse;
}
